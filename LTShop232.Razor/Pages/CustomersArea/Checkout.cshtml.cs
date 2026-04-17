using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LTShop232.Razor.Services.CustomerArea;
using LTShop232.Razor.VMs;

namespace LTShop232.Razor.Pages.CustomersArea
{
    public class CheckoutModel : PageModel
    {
        private readonly CartClient _cartClient;
        private readonly OrderClient _orderClient;
        private readonly AddressClient _addressClient;
        private readonly UserClient _userClient;

        public CheckoutModel(
            CartClient cartClient,
            OrderClient orderClient,
            AddressClient addressClient,
            UserClient userClient)
        {
            _cartClient = cartClient;
            _orderClient = orderClient;
            _addressClient = addressClient;
            _userClient = userClient;
        }

        [BindProperty]
        public CheckoutVm Checkout { get; set; } = new();

        public List<AddressVm> AddressList { get; set; } = new();

        // =========================
        // LOAD CHECKOUT
        // =========================
        public async Task OnGetAsync()
        {
            Checkout.Cart = await _cartClient.GetMyCartAsync();
            Checkout.FullName = await _userClient.GetFullNameAsync();
            AddressList = await _addressClient.GetAddressesAsync();
        }

        // =========================
        // SUBMIT CHECKOUT
        // =========================
        public async Task<IActionResult> OnPostAsync()
        {
            // Load lại dữ liệu khi post fail
            Checkout.Cart = await _cartClient.GetMyCartAsync();
            AddressList = await _addressClient.GetAddressesAsync();

            if (Checkout.Cart == null ||
                Checkout.Cart.Items == null ||
                !Checkout.Cart.Items.Any())
            {
                ModelState.AddModelError("", "Giỏ hàng trống");
                return Page();
            }

            if (string.IsNullOrEmpty(Checkout.AddressId))
            {
                ModelState.AddModelError("", "Vui lòng chọn địa chỉ");
                return Page();
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Gửi xuống API
            var request = new CheckoutVm
            {
                AddressId = Checkout.AddressId,
                Note = Checkout.Note,
                PaymentMethod = Checkout.PaymentMethod
            };

            var result = await _orderClient.CheckoutAsync(request);

            if (result == null || !result.Success)
            {
                ModelState.AddModelError("", "Đặt hàng thất bại");
                return Page();
            }

            // =========================
            // 🔥 Nếu MOMO
            // =========================
            if (Checkout.PaymentMethod == 1)
            {
                var payUrl = await _orderClient
                    .CreateVnpayPaymentAsync(result.OrderId);

                if (!string.IsNullOrEmpty(payUrl))
                {
                    return Redirect(payUrl); // sang VNPay
                }

                ModelState.AddModelError("", "Không tạo được link thanh toán VNPay");
                return Page();
            }

            // =========================
            // COD
            // =========================
            TempData["Message"] = "Đặt hàng thành công!";
            return RedirectToPage("/CustomersArea/Orders/Index");
        }
    }
}