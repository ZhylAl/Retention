using Microsoft.EntityFrameworkCore;
using Retention.Data;

if (args is not ["--migrate"] and not ["--seed"])
{
    Console.WriteLine("Use --migrate to apply migrations or --seed to also load sample data.");
    return;
}

await using var db = new RetentionDbContext();
await db.Database.MigrateAsync();

if (args[0] == "--seed")
{
    var sql = await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "Data", "Seed.sql"));
    await db.Database.ExecuteSqlRawAsync(sql);
}

Console.WriteLine($"Customers: {await db.Customers.CountAsync()}, contracts: {await db.Contracts.CountAsync()}, promotions: {await db.Promotions.CountAsync()}");
