using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Pos.Web.Features.ProductCatalog.Core;
using Pos.Web.Features.ProductCatalog.Flow;
using Pos.Web.Features.ProductCatalog.Port;

namespace Pos.Web.Features.ProductCatalog.Pages;

public class EditModel : PageModel
{
    private readonly UpdateProductHandler _updateProductHandler;
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;

    public EditModel(UpdateProductHandler updateProductHandler, IProductRepository productRepository, ICategoryRepository categoryRepository)
    {
        _updateProductHandler = updateProductHandler;
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public List<Category> Categories { get; set; } = new();
    public string? ErrorMessage { get; set; }

    public class InputModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Sku { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public Guid CategoryId { get; set; }
    }

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        var product = await _productRepository.GetByIdAsync(id);
        if (product is null)
            return RedirectToPage("/Products");

        Categories = await _categoryRepository.GetAllAsync();

        Input = new InputModel
        {
            Id = product.Id,
            Name = product.Name,
            Sku = product.Sku,
            Description = product.Description,
            Price = product.Price,
            CategoryId = product.CategoryId
        };

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        Categories = await _categoryRepository.GetAllAsync();

        var command = new UpdateProductCommand(Input.Id, Input.Name, Input.Sku, Input.Description, Input.Price, Input.CategoryId);
        var product = await _updateProductHandler.HandleAsync(command);

        if (product is null)
        {
            ErrorMessage = "Failed to update product. Please check the input and try again.";
            return Page();
        }

        return RedirectToPage("/Products");
    }
}
