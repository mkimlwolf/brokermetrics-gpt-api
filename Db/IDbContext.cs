using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace BrokerMetrics.Gpt.Api.Db
{
    public interface IDbContext
    {
        ChangeTracker ChangeTracker { get; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
