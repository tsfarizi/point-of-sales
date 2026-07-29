using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Pos.Web.Features.ProductCatalog.Core;
using Pos.Web.Features.ProductCatalog.Flow;
using Pos.Web.Features.ProductCatalog.Port;

namespace Pos.Web.Features.ProductCatalog.Pages;

public class IndexModel : PageModel
{
    private readonly GetProductsHandler _getProductsHandler;
    private readonly ICategoryRepository _categoryRepository;

    public IndexModel(GetProductsHandler getProductsHandler, ICategoryRepository categoryRepository)
    {
        _getProductsHandler = getProductsHandler;
        _categoryRepository = categoryRepository;
    }

    public List<Product> Products { get; set; } = new();
    public List<Category> Categories { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? SearchTerm { get; set; }

    [BindProperty(SupportsGet = true)]
    public Guid? CategoryId { get; set; }

    public async Task OnGetAsync()
    {
        Categories = await _categoryRepository.GetAllAsync();
        Products = await _getProductsHandler.HandleAsync(new GetProductsQuery(SearchTerm, CategoryId));
    }
}
