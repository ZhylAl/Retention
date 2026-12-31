using Microsoft.EntityFrameworkCore;

namespace Retention.Infrastructure.Persistence;

public static class DatabaseSetup
{
    public static async Task RunAsync(RetentionDbContext db, bool seed)
    {
        await db.Database.MigrateAsync();

        if (seed)
        {
            var path = Path.Combine(AppContext.BaseDirectory, "Persistence", "Seed", "Seed.sql");
            var sql = await File.ReadAllTextAsync(path);
            await db.Database.ExecuteSqlRawAsync(sql);
        }

        Console.WriteLine($"Customers: {await db.Customers.CountAsync()}, contracts: {await db.Contracts.CountAsync()}, promotions: {await db.Promotions.CountAsync()}");
    }
}
