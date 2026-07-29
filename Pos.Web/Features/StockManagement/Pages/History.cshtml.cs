using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pos.Web.Features.StockManagement.Core;
using Pos.Web.Features.StockManagement.Flow;
using Pos.Web.Features.StockManagement.Port;

namespace Pos.Web.Features.StockManagement.Pages;

public class HistoryModel : PageModel
{
    private readonly GetStockHistoryHandler _getStockHistoryHandler;

    public HistoryModel(GetStockHistoryHandler getStockHistoryHandler)
    {
        _getStockHistoryHandler = getStockHistoryHandler;
    }

    public List<StockMovement> Movements { get; set; } = new();
    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnGetAsync(Guid? stockId)
    {
        if (!stockId.HasValue)
        {
            return RedirectToPage("/Stock");
        }

        try
        {
            Movements = await _getStockHistoryHandler.HandleAsync(new GetStockHistoryQuery(stockId.Value));
        }
        catch
        {
            ErrorMessage = "Failed to load stock history.";
        }

        return Page();
    }
}
