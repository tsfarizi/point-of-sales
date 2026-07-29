using Microsoft.EntityFrameworkCore;
using Pos.Web.Data;
using Pos.Web.Features.TransactionHistory.Core;
using Pos.Web.Features.TransactionHistory.Port;

namespace Pos.Web.Features.TransactionHistory.Adapter;

public class EfTransactionRecordRepository : ITransactionRecordRepository
{
    private readonly AppDbContext _context;

    public EfTransactionRecordRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<TransactionRecord?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _context.TransactionRecords
            .Include(r => r.Items)
            .FirstOrDefaultAsync(r => r.Id == id, ct);
    }

    public async Task<TransactionRecord?> GetByOriginalTransactionIdAsync(Guid transactionId, CancellationToken ct = default)
    {
        return await _context.TransactionRecords
            .Include(r => r.Items)
            .FirstOrDefaultAsync(r => r.OriginalTransactionId == transactionId, ct);
    }

    public async Task<List<TransactionRecord>> GetAllAsync(
        DateTime? startDate = null,
        DateTime? endDate = null,
        string? searchTerm = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken ct = default)
    {
        var query = _context.TransactionRecords
            .Include(r => r.Items)
            .AsQueryable();

        if (startDate.HasValue)
            query = query.Where(r => r.TransactionDate >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(r => r.TransactionDate <= endDate.Value);

        if (!string.IsNullOrWhiteSpace(searchTerm))
            query = query.Where(r => r.TransactionNumber.Contains(searchTerm));

        return await query
            .OrderByDescending(r => r.TransactionDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);
    }

    public async Task<int> GetCountAsync(
        DateTime? startDate = null,
        DateTime? endDate = null,
        string? searchTerm = null,
        CancellationToken ct = default)
    {
        var query = _context.TransactionRecords.AsQueryable();

        if (startDate.HasValue)
            query = query.Where(r => r.TransactionDate >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(r => r.TransactionDate <= endDate.Value);

        if (!string.IsNullOrWhiteSpace(searchTerm))
            query = query.Where(r => r.TransactionNumber.Contains(searchTerm));

        return await query.CountAsync(ct);
    }

    public async Task<List<TransactionRecord>> GetByDateAsync(DateTime date, CancellationToken ct = default)
    {
        return await _context.TransactionRecords
            .Include(r => r.Items)
            .Where(r => r.TransactionDate.Date == date.Date)
            .OrderBy(r => r.TransactionDate)
            .ToListAsync(ct);
    }

    public async Task AddAsync(TransactionRecord record, CancellationToken ct = default)
    {
        _context.TransactionRecords.Add(record);
        await _context.SaveChangesAsync(ct);
    }
}
