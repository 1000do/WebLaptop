using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LTShop232.Razor.Services.CustomerArea;
using LTShop232.Razor.VMs;

namespace LTShop232.Razor.Pages.User;

public class RegisterModel : PageModel
{
    private readonly UserClient _userClient;

    public RegisterModel(UserClient userClient)
    {
        _userClient = userClient;
    }

    [BindProperty]
    public RegisterVm Vm { get; set; } = new();

    public string? Message { get; set; }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var ok = await _userClient.RegisterAsync(Vm);

        if (!ok)
        {
            Message = "Đăng ký thất bại (username/email có thể đã tồn tại)";
            return Page();
        }

        Message = "Đăng ký thành công — bạn có thể đăng nhập";
        ModelState.Clear();
        Vm = new();

        return Page();
    }
}