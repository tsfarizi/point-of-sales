using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pos.Web.Features.PointOfSale.Core;
using Pos.Web.Features.PointOfSale.Flow;
using Pos.Web.Features.PointOfSale.Port;
using Pos.Web.Features.ProductCatalog.Core;
using Pos.Web.Features.ProductCatalog.Port;

namespace Pos.Web.Features.PointOfSale.Pages;

public class POSIndexModel : PageModel
{
    private readonly CreateTransactionHandler _createTransactionHandler;
    private readonly AddToCartHandler _addToCartHandler;
    private readonly GetCartHandler _getCartHandler;
    private readonly IProductRepository _productRepository;
    private readonly ITransactionRepository _transactionRepository;

    public POSIndexModel(
        CreateTransactionHandler createTransactionHandler,
        AddToCartHandler addToCartHandler,
        GetCartHandler getCartHandler,
        IProductRepository productRepository,
        ITransactionRepository transactionRepository)
    {
        _createTransactionHandler = createTransactionHandler;
        _addToCartHandler = addToCartHandler;
        _getCartHandler = getCartHandler;
        _productRepository = productRepository;
        _transactionRepository = transactionRepository;
    }

    public List<Product> Products { get; set; } = new();
    public Transaction? CurrentTransaction { get; set; }
    public string? ErrorMessage { get; set; }
    public string? SuccessMessage { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? SearchTerm { get; set; }

    [BindProperty]
    public Guid? TransactionId { get; set; }

    public async Task OnGetAsync()
    {
        Products = await _productRepository.GetAllAsync(SearchTerm);

        var userId = GetUserId();
        if (userId.HasValue)
        {
            CurrentTransaction = await _transactionRepository.GetPendingByUserIdAsync(userId.Value);
            if (CurrentTransaction is not null)
                TransactionId = CurrentTransaction.Id;
        }
    }

    public async Task<IActionResult> OnPostStartTransactionAsync()
    {
        var userId = GetUserId();
        if (!userId.HasValue)
            return RedirectToPage("/Authentication/Login");

        var transaction = await _createTransactionHandler.HandleAsync(new CreateTransactionCommand(userId.Value));
        if (transaction is null)
        {
            ErrorMessage = "Failed to create transaction.";
            Products = await _productRepository.GetAllAsync(SearchTerm);
            return Page();
        }

        return RedirectToPage(new { TransactionId = transaction.Id });
    }

    public async Task<IActionResult> OnPostAddToCartAsync(Guid productId, int quantity)
    {
        if (!TransactionId.HasValue)
            return RedirectToPage(new { SearchTerm });

        var transaction = await _addToCartHandler.HandleAsync(
            new AddToCartCommand(TransactionId.Value, productId, quantity));

        if (transaction is null)
        {
            ErrorMessage = "Failed to add item to cart. Check stock availability.";
        }
        else
        {
            SuccessMessage = "Item added to cart.";
        }

        Products = await _productRepository.GetAllAsync(SearchTerm);
        CurrentTransaction = await _getCartHandler.HandleAsync(new GetCartQuery(TransactionId.Value));
        return Page();
    }

    private Guid? GetUserId()
    {
        var claim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
        if (claim is null || !Guid.TryParse(claim.Value, out var userId))
            return null;
        return userId;
    }
}
