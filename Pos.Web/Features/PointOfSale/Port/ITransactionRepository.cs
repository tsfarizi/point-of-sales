using Pos.Web.Features.PointOfSale.Core;

namespace Pos.Web.Features.PointOfSale.Port;

public interface ITransactionRepository
{
    Task<Transaction?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Transaction?> GetPendingByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task<List<Transaction>> GetRecentAsync(int count = 10, CancellationToken ct = default);
    Task AddAsync(Transaction transaction, CancellationToken ct = default);
    Task UpdateAsync(Transaction transaction, CancellationToken ct = default);
}
