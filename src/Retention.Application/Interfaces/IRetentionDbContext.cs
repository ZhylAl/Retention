namespace Retention.Application.Interfaces;

public interface IRetentionDbContext
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
