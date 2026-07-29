using Microsoft.EntityFrameworkCore;
using Pos.Web.Data;
using Pos.Web.Features.StockManagement.Core;
using Pos.Web.Features.StockManagement.Port;

namespace Pos.Web.Features.StockManagement.Adapter;

public class EfStockMovementRepository : IStockMovementRepository
{
    private readonly AppDbContext _context;

    public EfStockMovementRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<StockMovement>> GetByStockIdAsync(Guid stockId, CancellationToken ct = default)
    {
        return await _context.StockMovements
            .Where(m => m.StockId == stockId)
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync(ct);
    }

    public async Task AddAsync(StockMovement movement, CancellationToken ct = default)
    {
        _context.StockMovements.Add(movement);
        await _context.SaveChangesAsync(ct);
    }
}
