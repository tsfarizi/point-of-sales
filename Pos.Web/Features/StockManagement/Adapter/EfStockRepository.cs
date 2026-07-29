using Microsoft.EntityFrameworkCore;
using Pos.Web.Data;
using Pos.Web.Features.StockManagement.Core;
using Pos.Web.Features.StockManagement.Port;

namespace Pos.Web.Features.StockManagement.Adapter;

public class EfStockRepository : IStockRepository
{
    private readonly AppDbContext _context;

    public EfStockRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Stock?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _context.Stocks
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id, ct);
    }

    public async Task<Stock?> GetByProductIdAsync(Guid productId, CancellationToken ct = default)
    {
        return await _context.Stocks
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.ProductId == productId, ct);
    }

    public async Task<List<Stock>> GetAllAsync(bool lowStockOnly = false, CancellationToken ct = default)
    {
        var query = _context.Stocks.AsNoTracking().AsQueryable();

        if (lowStockOnly)
        {
            query = query.Where(s => s.Quantity < s.MinimumQuantity);
        }

        return await query.OrderBy(s => s.Quantity).ToListAsync(ct);
    }

    public async Task AddAsync(Stock stock, CancellationToken ct = default)
    {
        _context.Stocks.Add(stock);
        await _context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Stock stock, CancellationToken ct = default)
    {
        _context.Stocks.Update(stock);
        await _context.SaveChangesAsync(ct);
    }
}
