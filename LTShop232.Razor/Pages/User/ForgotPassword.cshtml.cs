using LTShop232.Razor.Services.CustomerArea;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text;
using System.Text.Json;

namespace LTShop232.Razor.Pages.User
{
    public class ForgotPasswordModel : PageModel
    {
        private readonly AuthClient _authClient;

        public ForgotPasswordModel(AuthClient authClient)
        {
            _authClient = authClient;
        }

        [BindProperty]
        public string Username { get; set; }

        [BindProperty]
        public string Otp { get; set; }

        [BindProperty]
        public string NewPassword { get; set; }

        [TempData]
        public bool OtpSent { get; set; }

        public string Message { get; set; }

        public async Task<IActionResult> OnPostSendOtp()
        {
            var success = await _authClient.SendOtp(Username);

            if (success)
            {
                OtpSent = true;
                Message = "OTP đã gửi qua email";
            }
            else
            {
                Message = "Username không hợp lệ";
            }

            return Page();
        }

        public async Task<IActionResult> OnPostResetPassword()
        {
            var success = await _authClient.ResetPassword(
                Username,
                Otp,
                NewPassword
            );

            if (success)
            {
                return RedirectToPage("/User/Login");
            }

            Message = "OTP sai hoặc hết hạn";

            return Page();
        }
    }
}