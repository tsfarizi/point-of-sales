using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Pos.Web.Features.ProductCatalog.Core;
using Pos.Web.Features.ProductCatalog.Flow;
using Pos.Web.Features.ProductCatalog.Port;

namespace Pos.Web.Features.ProductCatalog.Pages;

public class CreateModel : PageModel
{
    private readonly CreateProductHandler _createProductHandler;
    private readonly ICategoryRepository _categoryRepository;

    public CreateModel(CreateProductHandler createProductHandler, ICategoryRepository categoryRepository)
    {
        _createProductHandler = createProductHandler;
        _categoryRepository = categoryRepository;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public List<Category> Categories { get; set; } = new();
    public string? ErrorMessage { get; set; }

    public class InputModel
    {
        public string Name { get; set; } = string.Empty;
        public string Sku { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public Guid CategoryId { get; set; }
    }

    public async Task OnGetAsync()
    {
        Categories = await _categoryRepository.GetAllAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        Categories = await _categoryRepository.GetAllAsync();

        var command = new CreateProductCommand(Input.Name, Input.Sku, Input.Description, Input.Price, Input.CategoryId);
        var product = await _createProductHandler.HandleAsync(command);

        if (product is null)
        {
            ErrorMessage = "Failed to create product. Please check the input and try again.";
            return Page();
        }

        return RedirectToPage("/Products");
    }
}
