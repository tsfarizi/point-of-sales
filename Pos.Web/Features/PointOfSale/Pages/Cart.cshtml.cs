using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pos.Web.Features.PointOfSale.Core;
using Pos.Web.Features.PointOfSale.Flow;
using Pos.Web.Features.PointOfSale.Port;

namespace Pos.Web.Features.PointOfSale.Pages;

public class CartModel : PageModel
{
    private readonly GetCartHandler _getCartHandler;
    private readonly RemoveFromCartHandler _removeFromCartHandler;
    private readonly CompleteTransactionHandler _completeTransactionHandler;
    private readonly ITransactionRepository _transactionRepository;

    public CartModel(
        GetCartHandler getCartHandler,
        RemoveFromCartHandler removeFromCartHandler,
        CompleteTransactionHandler completeTransactionHandler,
        ITransactionRepository transactionRepository)
    {
        _getCartHandler = getCartHandler;
        _removeFromCartHandler = removeFromCartHandler;
        _completeTransactionHandler = completeTransactionHandler;
        _transactionRepository = transactionRepository;
    }

    public Transaction? Transaction { get; set; }
    public string? ErrorMessage { get; set; }

    [BindProperty(SupportsGet = true)]
    public Guid TransactionId { get; set; }

    [BindProperty]
    public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.Cash;

    [BindProperty]
    public decimal AmountPaid { get; set; }

    public async Task<IActionResult> OnGetAsync(Guid transactionId)
    {
        TransactionId = transactionId;
        Transaction = await _getCartHandler.HandleAsync(new GetCartQuery(transactionId));

        if (Transaction is null)
        {
            ErrorMessage = "Transaction not found.";
            return Page();
        }

        return Page();
    }

    public async Task<IActionResult> OnPostRemoveItemAsync(Guid productId)
    {
        var transaction = await _removeFromCartHandler.HandleAsync(
            new RemoveFromCartCommand(TransactionId, productId));

        if (transaction is null)
        {
            ErrorMessage = "Failed to remove item.";
        }

        Transaction = await _getCartHandler.HandleAsync(new GetCartQuery(TransactionId));
        return Page();
    }

    public async Task<IActionResult> OnPostCompleteAsync()
    {
        Transaction = await _getCartHandler.HandleAsync(new GetCartQuery(TransactionId));
        if (Transaction is null)
        {
            ErrorMessage = "Transaction not found.";
            return Page();
        }

        if (AmountPaid < Transaction.TotalAmount)
        {
            ErrorMessage = "Amount paid is less than total.";
            return Page();
        }

        var completedTransaction = await _completeTransactionHandler.HandleAsync(
            new CompleteTransactionCommand(TransactionId, PaymentMethod, AmountPaid));

        if (completedTransaction is null)
        {
            ErrorMessage = "Failed to complete transaction. Check stock availability.";
            return Page();
        }

        return RedirectToPage("/POS/Receipt", new { transactionId = completedTransaction.Id });
    }
}
