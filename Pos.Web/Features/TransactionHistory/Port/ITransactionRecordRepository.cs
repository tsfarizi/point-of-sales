using Pos.Web.Features.TransactionHistory.Core;

namespace Pos.Web.Features.TransactionHistory.Port;

public interface ITransactionRecordRepository
{
    Task<TransactionRecord?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<TransactionRecord?> GetByOriginalTransactionIdAsync(Guid transactionId, CancellationToken ct = default);
    Task<List<TransactionRecord>> GetAllAsync(DateTime? startDate = null, DateTime? endDate = null, string? searchTerm = null, int page = 1, int pageSize = 20, CancellationToken ct = default);
    Task<int> GetCountAsync(DateTime? startDate = null, DateTime? endDate = null, string? searchTerm = null, CancellationToken ct = default);
    Task<List<TransactionRecord>> GetByDateAsync(DateTime date, CancellationToken ct = default);
    Task AddAsync(TransactionRecord record, CancellationToken ct = default);
}
