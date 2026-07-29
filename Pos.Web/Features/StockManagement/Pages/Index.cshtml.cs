using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pos.Web.Features.StockManagement.Core;
using Pos.Web.Features.StockManagement.Flow;
using Pos.Web.Features.StockManagement.Port;

namespace Pos.Web.Features.StockManagement.Pages;

public class StockIndexModel : PageModel
{
    private readonly GetStockHandler _getStockHandler;

    public StockIndexModel(GetStockHandler getStockHandler)
    {
        _getStockHandler = getStockHandler;
    }

    public List<Stock> Stocks { get; set; } = new();
    public bool LowStockOnly { get; set; }
    public string? ErrorMessage { get; set; }
    public string? SuccessMessage { get; set; }

    public async Task OnGetAsync(bool? lowStockOnly)
    {
        LowStockOnly = lowStockOnly ?? false;

        try
        {
            Stocks = await _getStockHandler.HandleAsync(new GetStockQuery(LowStockOnly));
        }
        catch
        {
            ErrorMessage = "Failed to load stock data.";
        }
    }
}
