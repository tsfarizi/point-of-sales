using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Pos.Web.Features.ProductCatalog.Core;
using Pos.Web.Features.ProductCatalog.Port;

namespace Pos.Web.Features.ProductCatalog.Pages;

public class DetailsModel : PageModel
{
    private readonly IProductRepository _productRepository;

    public DetailsModel(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public Product? Product { get; set; }

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        Product = await _productRepository.GetByIdAsync(id);
        if (Product is null)
            return RedirectToPage("/Products");

        return Page();
    }
}
