using LTShop232.Razor.Services.CustomerArea;
using LTShop232.Razor.VMs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LTShop232.Razor.Pages.CustomersArea
{
    public class ProductDetailModel : PageModel
    {
        private readonly HomepageClient _client;
        private readonly ReviewClient _reviewClient;

        public ProductDetailModel(HomepageClient client, ReviewClient reviewClient)
        {
            _client = client;
            _reviewClient = reviewClient;
        }

        // 👉 ViewModel dùng trực tiếp từ API
        public ProductDetailVm Vm { get; private set; } = null!;

        [BindProperty]
        public ReviewCreateVm ReviewForm { get; set; } = new ReviewCreateVm();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            await LoadData(id);
            if (Vm == null) return NotFound();

            ReviewForm.ProductId = id;
            return Page();
        }

        public async Task<IActionResult> OnPostSubmitReviewAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadData(ReviewForm.ProductId);
                if (Vm == null) return NotFound();
                return Page();
            }
            var success = await _reviewClient.CreateReviewAsync(ReviewForm);
            if (success)
            {
                TempData["Toast"] = "Cảm ơn bạn đã đánh giá.";
            }
            else
            {
                TempData["Error"] = "Đã có lỗi xảy ra khi gửi đánh giá.";
            }
            return RedirectToPage(new { id = ReviewForm.ProductId });
        }

        public async Task<IActionResult> OnPostDeleteReviewAsync(int reviewId, int productId)
        {
            var success = await _reviewClient.DeleteReviewAsync(reviewId);
            if (success)
            {
                TempData["Toast"] = "Đã xóa đánh giá thành công.";
            }
            else
            {
                TempData["Error"] = "Đã có lỗi xảy ra khi xóa đánh giá.";
            }
            return RedirectToPage(new { id = productId });
        }

        private async Task LoadData(int id)
        {
            var data = await _client.GetProductDetailAsync(id);
            if (data != null)
            {
                Vm = data;
                Vm.CurrentUserId = HttpContext.Session.GetInt32("UserId") ?? 0;
            }
        }
    }
}
