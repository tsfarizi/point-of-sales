using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pos.Web.Features.StockManagement.Core;
using Pos.Web.Features.StockManagement.Flow;
using Pos.Web.Features.StockManagement.Port;

namespace Pos.Web.Features.StockManagement.Pages;

public class AdjustModel : PageModel
{
    private readonly AdjustStockHandler _adjustStockHandler;

    public AdjustModel(AdjustStockHandler adjustStockHandler)
    {
        _adjustStockHandler = adjustStockHandler;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string? ErrorMessage { get; set; }

    public class InputModel
    {
        public Guid StockId { get; set; }
        public string Type { get; set; } = "Adjustment";
        public int Quantity { get; set; }
        public string Reason { get; set; } = string.Empty;
    }

    public IActionResult OnGet(Guid? stockId)
    {
        if (stockId.HasValue)
        {
            Input.StockId = stockId.Value;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!Enum.TryParse<MovementType>(Input.Type, out var movementType))
        {
            ErrorMessage = "Invalid movement type.";
            return Page();
        }

        var command = new AdjustStockCommand(Input.StockId, movementType, Input.Quantity, Input.Reason);
        var stock = await _adjustStockHandler.HandleAsync(command);

        if (stock is null)
        {
            ErrorMessage = "Failed to adjust stock. Please check the input and try again.";
            return Page();
        }

        return RedirectToPage("/Stock");
    }
}
