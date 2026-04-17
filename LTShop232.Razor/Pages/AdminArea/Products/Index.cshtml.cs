using LTShop232.Razor.Services;
using LTShop232.Razor.VMs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LTShop232.Razor.Pages.AdminArea.Products;

public class IndexModel : PageModel
{
    private readonly ProductClient _products;
    private readonly MasterDataClient _master;

    public IndexModel(ProductClient products, MasterDataClient master)
    {
        _products = products;
        _master = master;
    }

    public List<ProductViewVm> Products { get; set; } = new();

    [BindProperty]
    public ProductFormVm Form { get; set; } = new();

    public List<MasterDataVm> Categories { get; set; } = new();
    public bool IsLaptop => Form.CategoryId == 1;
    public List<MasterDataVm> Types { get; set; } = new();
    public List<MasterDataVm> Cpus { get; set; } = new();
    public List<MasterDataVm> Colors { get; set; } = new();

    public async Task OnGetAsync(int? editId)
    {
        await LoadAsync();

        if (!editId.HasValue)
            return;

        var product = Products.FirstOrDefault(p => p.ProductId == editId.Value);
        if (product == null)
            return;

        Form = new ProductFormVm
        {
            ProductId = product.ProductId,
            CategoryId = product.CategoryId,
            Name = product.Name,
            Description = product.Description,
            Company = product.Company,
            Stock = product.Stock,
            Price = product.Price,
            Discount = product.Discount,
            TypeId = product.TypeId,
            CpuId = product.CpuId,
            ColorId = product.ColorId,

            // 🔥 CHỈ GIỮ URL – KHÔNG FILE
            ExistingImages = product.Images,
            NewImages = new List<IFormFile>() 
        };
    }




    public async Task<IActionResult> OnPostSaveAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadAsync();
            return Page();
        }

        if (Form.ProductId == 0)
        {
            if (Form.CategoryId != 1)
            {
                Form.CpuId = null;
            }
            await _products.CreateAsync(Form);
            TempData["Toast"] = "Product created successfully.";
        }
        else
        {
            if (Form.CategoryId != 1)
            {
                Form.CpuId = null;
            }
            await _products.UpdateAsync(Form);
            TempData["Toast"] = "Product updated successfully.";
        }
        return RedirectToPage();
    }
    public async Task<IActionResult> OnPostCreateAsync()
    {
        await _products.CreateAsync(Form);

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        await _products.DeleteAsync(id);
        TempData["Toast"] = "Product delete successfully.";
        return RedirectToPage();
    }

    private async Task LoadAsync()
    {
        Products = await _products.GetAllAsync();
        Categories = await _master.GetCategoriesAsync();
        Types = await _master.GetTypesAsync();
        Cpus = await _master.GetCpusAsync();
        Colors = await _master.GetColorsAsync();
    }
}
