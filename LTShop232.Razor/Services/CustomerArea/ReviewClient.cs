

namespace LTShop232.Razor.Services.CustomerArea
{
    public class ReviewClient
    {
        private readonly HttpClient _http;
        private readonly IHttpContextAccessor _contextAccessor;
        public ReviewClient(ApiClient api, IHttpContextAccessor contextAccessor)
        {
            _http = api.Http;
            _contextAccessor = contextAccessor;
        }
        private void AttachToken()
        {
            var token = _contextAccessor.HttpContext?.Session.GetString("JwtToken");
            if (!string.IsNullOrEmpty(token))
            {
                _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
        }
        public async Task<List<ReviewVm>> GetReviewsByProductIdAsync(int productId)
        {
            try
            {
                return await _http.GetFromJsonAsync<List<ReviewVm>>($"api/review/product/{productId}") ?? new();
            }
            catch (Exception ex)
            {
                return new();
            }
        }

        public async Task<bool> CreateReviewAsync(ReviewCreateVm vm)
        {
            try
            {
                AttachToken();
                var response = await _http.PostAsJsonAsync("api/review", vm);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<bool> UpdateReviewAsync(ReviewUpdateVm vm)
        {
            AttachToken();
            var res = await _http.PutAsJsonAsync($"api/review/{vm.ReviewId}", vm);
            return res.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteReviewAsync(int reviewId)
        {
            AttachToken();
            var res = await _http.DeleteAsync($"api/review/{reviewId}");
            return res.IsSuccessStatusCode;
        }

    }
}
