using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pos.Web.Features.TransactionHistory.Core;
using Pos.Web.Features.TransactionHistory.Flow;

namespace Pos.Web.Features.TransactionHistory.Pages;

public class TransactionDetailsModel : PageModel
{
    private readonly GetTransactionDetailHandler _getDetailHandler;

    public TransactionDetailsModel(GetTransactionDetailHandler getDetailHandler)
    {
        _getDetailHandler = getDetailHandler;
    }

    public TransactionRecord? Transaction { get; set; }
    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnGetAsync(Guid? id)
    {
        if (!id.HasValue)
            return RedirectToPage("/Transactions");

        try
        {
            Transaction = await _getDetailHandler.HandleAsync(new GetTransactionDetailQuery(id.Value));

            if (Transaction is null)
                ErrorMessage = "Transaction not found.";
        }
        catch
        {
            ErrorMessage = "Failed to load transaction details.";
        }

        return Page();
    }
}
