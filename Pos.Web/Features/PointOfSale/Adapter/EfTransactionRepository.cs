using Microsoft.EntityFrameworkCore;
using Pos.Web.Data;
using Pos.Web.Features.PointOfSale.Core;
using Pos.Web.Features.PointOfSale.Port;

namespace Pos.Web.Features.PointOfSale.Adapter;

public class EfTransactionRepository : ITransactionRepository
{
    private readonly AppDbContext _context;

    public EfTransactionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Transaction?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _context.Transactions
            .AsNoTracking()
            .Include(t => t.Items)
            .FirstOrDefaultAsync(t => t.Id == id, ct);
    }

    public async Task<Transaction?> GetPendingByUserIdAsync(Guid userId, CancellationToken ct = default)
    {
        return await _context.Transactions
            .AsNoTracking()
            .Include(t => t.Items)
            .FirstOrDefaultAsync(t => t.UserId == userId && t.Status == TransactionStatus.Pending, ct);
    }

    public async Task<List<Transaction>> GetRecentAsync(int count = 10, CancellationToken ct = default)
    {
        return await _context.Transactions
            .AsNoTracking()
            .Include(t => t.Items)
            .OrderByDescending(t => t.CreatedAt)
            .Take(count)
            .ToListAsync(ct);
    }

    public async Task AddAsync(Transaction transaction, CancellationToken ct = default)
    {
        _context.Transactions.Add(transaction);
        await _context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Transaction transaction, CancellationToken ct = default)
    {
        await _context.Database.ExecuteSqlRawAsync(
            @"UPDATE ""Transactions"" 
              SET ""SubTotal"" = @p0, ""TaxAmount"" = @p1, ""TotalAmount"" = @p2, 
                  ""AmountPaid"" = @p3, ""ChangeAmount"" = @p4, ""Status"" = @p5, ""CompletedAt"" = @p6
              WHERE ""Id"" = @p7",
            new object[] { transaction.SubTotal, transaction.TaxAmount, transaction.TotalAmount,
                transaction.AmountPaid, transaction.ChangeAmount, (int)transaction.Status, transaction.CompletedAt,
                transaction.Id });

        foreach (var item in transaction.Items)
        {
            var existing = await _context.TransactionItems
                .AsNoTracking()
                .FirstOrDefaultAsync(i => i.TransactionId == transaction.Id && i.ProductId == item.ProductId, ct);

            if (existing is not null)
            {
                await _context.Database.ExecuteSqlRawAsync(
                    @"UPDATE ""TransactionItems"" 
                      SET ""Quantity"" = @p0, ""TotalPrice"" = @p1
                      WHERE ""Id"" = @p2",
                    new object[] { item.Quantity, item.TotalPrice, existing.Id });
            }
            else
            {
                await _context.Database.ExecuteSqlRawAsync(
                    @"INSERT INTO ""TransactionItems"" (""Id"", ""TransactionId"", ""ProductId"", ""ProductName"", ""ProductSku"", ""Quantity"", ""UnitPrice"", ""TotalPrice"")
                      VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7)",
                    new object[] { item.Id, item.TransactionId, item.ProductId, item.ProductName, item.ProductSku,
                        item.Quantity, item.UnitPrice, item.TotalPrice });
            }
        }
    }
}
