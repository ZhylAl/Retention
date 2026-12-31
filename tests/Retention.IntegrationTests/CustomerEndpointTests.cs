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
