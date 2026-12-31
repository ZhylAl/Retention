using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Retention.Api.Controllers;
using Retention.Api.Exceptions;
using Retention.Application;
using Retention.Application.Customers.Dtos;
using Retention.Application.Interfaces;
using Retention.Core.Entities;
using Retention.Core.Enums;
using Retention.Infrastructure;
using Retention.Infrastructure.Persistence;
using Xunit;

namespace Retention.IntegrationTests;

public class CustomerEndpointTests
{
    private static async Task<WebApplication> StartApiAsync()
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddControllers().AddApplicationPart(typeof(CustomersController).Assembly);
        builder.Services.AddProblemDetails();
        builder.Services.AddExceptionHandler<ValidationExceptionHandler>();
        builder.Services.AddApplication();
        builder.Services.AddInfrastructure("Host=unused.invalid");

        // Keep the production DI registrations and replace only the database provider.
        var databaseName = Guid.NewGuid().ToString();
        builder.Services.RemoveAll<IDbContextOptionsConfiguration<RetentionDbContext>>();
        builder.Services.ConfigureDbContext<RetentionDbContext>(options => options.UseInMemoryDatabase(databaseName));

        var app = builder.Build();
        app.UseExceptionHandler();
        app.MapControllers();
        await app.StartAsync();
        return app;
    }

    private static async Task<Customer> SeedCustomerAsync(WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<RetentionDbContext>();
        var customer = new Customer
        {
            FirstName = "Anna", LastName = "Test", Address = "Old Street",
            DateOfBirth = new DateOnly(1990, 1, 1), Email = "anna@example.com",
            HasChildren = true, HasPet = true, MaritalStatus = MaritalStatus.Single,
            RegisteredAtUtc = new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            Status = CustomerStatus.Active
        };
        db.Customers.Add(customer);
        await db.SaveChangesAsync();
        return customer;
    }

    [Fact]
    public async Task Cancel_UpdatesOnlyTheSelectedContractAndRejectsRepeatCancellation()
    {
        await using var app = await StartApiAsync();
        var customer = await SeedCustomerAsync(app);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var id = Guid.NewGuid();
        await using (var scope = app.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<RetentionDbContext>();
            foreach (var contractId in new[] { id, Guid.NewGuid() })
            {
                var contract = new Contract
                {
                    ContractId = contractId, CustomerId = customer.CustomerId, ServiceId = Guid.NewGuid(),
                    ContractNumber = contractId.ToString(), Status = ContractStatus.Active,
                    SignedDate = today.AddDays(-1), StartDate = today, DurationMonths = 12
                };
                // InMemory does not compute PostgreSQL's generated EndDate column.
                db.Contracts.Add(contract).Property(c => c.EndDate).CurrentValue = today.AddMonths(12);
            }
            await db.SaveChangesAsync();
        }

        using var client = app.GetTestClient();
        var url = $"/api/contracts/{id}/cancel";
        using var response = await client.PostAsync(url, null);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        using var repeat = await client.PostAsync(url, null);
        Assert.Equal(HttpStatusCode.Conflict, repeat.StatusCode);
        using var missing = await client.PostAsync($"/api/contracts/{Guid.NewGuid()}/cancel", null);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);

        await using var read = app.Services.CreateAsyncScope();
        var contracts = read.ServiceProvider.GetRequiredService<RetentionDbContext>().Contracts;
        var cancelled = await contracts.SingleAsync(c => c.ContractId == id);
        Assert.Equal(ContractStatus.Cancelled, cancelled.Status);
        Assert.Equal(today, cancelled.CancelledDate);
        Assert.Equal(ContractStatus.Active, (await contracts.SingleAsync(c => c.ContractId != id)).Status);
    }

    [Fact]
    public async Task Update_ReplacesProfileAndPreservesServerFields()
    {
        await using var app = await StartApiAsync();
        var original = await SeedCustomerAsync(app);
        using var client = app.GetTestClient();
        var profile = new
        {
            firstName = "Alex", lastName = "Smith", address = "Warsaw",
            dateOfBirth = "1995-05-15", phoneNumber = "+48123456789", hasPet = false,
            customerId = Guid.NewGuid(), status = "Inactive", registeredAtUtc = "2024-01-01T00:00:00Z"
        };
        var url = $"/api/customers/{original.CustomerId}";
        using var response = await client.PutAsJsonAsync(url, profile);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var expected = new CustomerDto(original.CustomerId, "Alex", "Smith", "Active");
        Assert.Equal(expected, await response.Content.ReadFromJsonAsync<CustomerDto>());
        Assert.Equal(expected, await client.GetFromJsonAsync<CustomerDto>(url));

        await using var scope = app.Services.CreateAsyncScope();
        var saved = await scope.ServiceProvider.GetRequiredService<RetentionDbContext>().Customers.SingleAsync();
        Assert.Equal(original.RegisteredAtUtc, saved.RegisteredAtUtc);
        Assert.Equal(new DateOnly(1995, 5, 15), saved.DateOfBirth);
        Assert.Equal("Warsaw", saved.Address);
        Assert.Equal(profile.phoneNumber, saved.PhoneNumber);
        Assert.False(saved.HasPet);
        Assert.Null(saved.Email);
        Assert.Null(saved.HasChildren);
        Assert.Null(saved.MaritalStatus);
    }

    [Fact]
    public async Task Update_RejectsInvalidProfilesWithoutSaving()
    {
        await using var app = await StartApiAsync();
        var original = await SeedCustomerAsync(app);
        using var client = app.GetTestClient();
        var url = $"/api/customers/{original.CustomerId}";
        using var missingContact = await client.PutAsJsonAsync(url, new
        {
            firstName = "Alex", lastName = "Smith", address = "Warsaw", dateOfBirth = "1995-05-15"
        });
        Assert.Equal(HttpStatusCode.BadRequest, missingContact.StatusCode);
        using var afterRegistration = await client.PutAsJsonAsync(url, new
        {
            firstName = "Alex", lastName = "Smith", address = "Warsaw",
            dateOfBirth = "2020-01-02", email = "alex@example.com"
        });
        Assert.Equal(HttpStatusCode.BadRequest, afterRegistration.StatusCode);
        Assert.Equal("Anna", (await client.GetFromJsonAsync<CustomerDto>(url))?.FirstName);
    }

    [Fact]
    public async Task Update_ReturnsNotFoundForMissingCustomer()
    {
        await using var app = await StartApiAsync();
        using var client = app.GetTestClient();
        using var response = await client.PutAsJsonAsync($"/api/customers/{Guid.NewGuid()}", new
        {
            firstName = "Alex", lastName = "Smith", address = "Warsaw",
            dateOfBirth = "1995-05-15", email = "alex@example.com"
        });
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetCustomers_SearchesByNameEmailOrPhone()
    {
        await using var app = await StartApiAsync();
        using var client = app.GetTestClient();
        using var first = await client.PostAsJsonAsync("/api/customers", new
        {
            firstName = "Anna", lastName = "Smith", dateOfBirth = "1990-01-01",
            address = "Test Street", email = "hello@example.com"
        });
        using var second = await client.PostAsJsonAsync("/api/customers", new
        {
            firstName = "Alex", lastName = "Jones", dateOfBirth = "1990-01-01",
            address = "Test Street", phoneNumber = "+48123456789"
        });
        first.EnsureSuccessStatusCode();
        second.EnsureSuccessStatusCode();

        async Task<CustomerDto[]> Search(string suffix) =>
            await client.GetFromJsonAsync<CustomerDto[]>("/api/customers" + suffix)
                ?? throw new InvalidOperationException("Expected a customer list.");

        Assert.Equal("Anna", Assert.Single(await Search("?search=%20Nn%20")).FirstName);
        Assert.Equal("Anna", Assert.Single(await Search("?search=SMI")).FirstName);
        Assert.Equal("Anna", Assert.Single(await Search("?search=HELLO")).FirstName);
        Assert.Equal("Alex", Assert.Single(await Search("?search=4567")).FirstName);
        Assert.Empty(await Search("?search=missing"));
        Assert.Equal(2, (await Search("")).Length);
        Assert.Equal(2, (await Search("?search=%20")).Length);
    }

    [Fact]
    public async Task Create_ReturnsInactiveCustomerAndLocation()
    {
        await using var app = await StartApiAsync();
        using var client = app.GetTestClient();
        using var response = await client.PostAsJsonAsync("/api/customers", new
        {
            firstName = "Anna", lastName = "Test", dateOfBirth = "1990-01-01",
            address = "Test Street", email = "anna@example.com"
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var customer = await response.Content.ReadFromJsonAsync<CustomerDto>();
        Assert.NotNull(customer);
        Assert.NotEqual(Guid.Empty, customer.CustomerId);
        Assert.Equal(new CustomerDto(customer.CustomerId, "Anna", "Test", "Inactive"), customer);
        var location = response.Headers.Location;
        Assert.NotNull(location);
        Assert.Equal($"/api/customers/{customer.CustomerId}", location.AbsolutePath);
        Assert.Equal(customer, await client.GetFromJsonAsync<CustomerDto>(location));
    }

    [Fact]
    public async Task Create_ReturnsAllValidationErrorsWithoutSavingCustomer()
    {
        await using var app = await StartApiAsync();
        using var client = app.GetTestClient();
        using var response = await client.PostAsJsonAsync("/api/customers", new
        {
            firstName = "", lastName = "Test", address = "Test Street",
            dateOfBirth = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(1)
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<Microsoft.AspNetCore.Mvc.ValidationProblemDetails>();
        Assert.NotNull(problem);
        Assert.Contains("FirstName", problem.Errors.Keys);
        Assert.Contains("DateOfBirth", problem.Errors.Keys);
        Assert.Contains("Contact", problem.Errors.Keys);

        await using var scope = app.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<RetentionDbContext>();
        Assert.False(await db.Customers.AnyAsync());
    }

    [Fact]
    public async Task GetById_ReturnsCustomerFromRepository()
    {
        await using var app = await StartApiAsync();
        var id = Guid.NewGuid();
        await using (var scope = app.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<RetentionDbContext>();
            db.Customers.Add(new Customer
            {
                CustomerId = id,
                FirstName = "Anna",
                LastName = "Test",
                DateOfBirth = new DateOnly(1990, 1, 1),
                Address = "Test Street",
                Email = "anna@example.com",
                Status = CustomerStatus.Active
            });
            var context = scope.ServiceProvider.GetRequiredService<IRetentionDbContext>();
            Assert.Same(db, context);
            await context.SaveChangesAsync(CancellationToken.None);
        }

        using var client = app.GetTestClient();
        using var response = await client.GetAsync($"/api/customers/{id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var actual = await response.Content.ReadFromJsonAsync<CustomerDto>();
        Assert.Equal(new CustomerDto(id, "Anna", "Test", "Active"), actual);
    }

    [Fact]
    public async Task GetById_ReturnsNotFoundForMissingCustomer()
    {
        await using var app = await StartApiAsync();
        using var client = app.GetTestClient();
        using var response = await client.GetAsync($"/api/customers/{Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
