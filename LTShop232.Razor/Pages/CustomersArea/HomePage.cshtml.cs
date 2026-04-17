using LTShop232.Razor.Services.CustomerArea;
using LTShop232.Razor.VMs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace LTShop232.Razor.Pages.CustomersArea
{
    public class HomePageModel : PageModel
    {
        private readonly HomepageClient _homepage;

        public HomePageModel(HomepageClient homepage)
        {
            _homepage = homepage;
        }

        public HomepageVm Data { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            // ✅ Check role từ Claims hoặc session
            var roleClaim = User.FindFirst(ClaimTypes.Role)?.Value
                            ?? HttpContext.Session.GetString("RoleId");

            if (roleClaim == "ADMIN")
            {
                // redirect thẳng ADMIN sang dashboard
                return Redirect("/AdminArea/Dashboard/Index");
            }

            Data = await _homepage.GetHomepageAsync();
            return Page();
        }
    }
}
