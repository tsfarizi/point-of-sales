using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pos.Web.Features.PointOfSale.Core;
using Pos.Web.Features.PointOfSale.Port;

namespace Pos.Web.Features.PointOfSale.Pages;

public class ReceiptModel : PageModel
{
    private readonly ITransactionRepository _transactionRepository;

    public ReceiptModel(ITransactionRepository transactionRepository)
    {
        _transactionRepository = transactionRepository;
    }

    public Transaction? Transaction { get; set; }
    public string? ErrorMessage { get; set; }

    [BindProperty(SupportsGet = true)]
    public Guid TransactionId { get; set; }

    public async Task<IActionResult> OnGetAsync(Guid transactionId)
    {
        TransactionId = transactionId;
        Transaction = await _transactionRepository.GetByIdAsync(transactionId);

        if (Transaction is null)
        {
            ErrorMessage = "Transaction not found.";
        }

        return Page();
    }
}
