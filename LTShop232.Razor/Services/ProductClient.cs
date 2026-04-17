// Project code file locations (maintain this list at the top of each file):
// - LTShop232.Razor\Services\ProductClient.cs

using LTShop232.Razor.VMs;
using System.Net.Http.Headers;

namespace LTShop232.Razor.Services
{
    public class ProductClient
    {
        private readonly HttpClient _http;

        public ProductClient(ApiClient api)
        {
            _http = api.Http;
        }

        // =========================
        // GET
        // =========================
        public async Task<List<ProductViewVm>> GetAllAsync()
            => await _http.GetFromJsonAsync<List<ProductViewVm>>("api/products") ?? new();

        public async Task<ProductViewVm?> GetByIdAsync(int id)
            => await _http.GetFromJsonAsync<ProductViewVm>($"api/products/{id}");

        // =========================
        // CREATE
        // =========================
        public async Task CreateAsync(ProductFormVm dto)
        {
            using var content = BuildMultipart(dto);

            await SendAsync(() =>
                _http.PostAsync("api/products", content)
            );
        }

        // =========================
        // UPDATE
        // =========================
        public async Task UpdateAsync(ProductFormVm dto)
        {
            using var content = BuildMultipart(dto);

            await SendAsync(() =>
                _http.PutAsync($"api/products/{dto.ProductId}", content)
            );
        }

        // =========================
        // DELETE
        // =========================
        public async Task DeleteAsync(int id)
            => await _http.DeleteAsync($"api/products/{id}");

        // =====================================================
        // HELPERS
        // =====================================================

        private MultipartFormDataContent BuildMultipart(ProductFormVm dto)
        {
            var content = new MultipartFormDataContent();

            // ===== scalar =====
            content.Add(new StringContent(dto.ProductId.ToString()), "ProductId");
            content.Add(new StringContent(dto.Name ?? ""), "Name");
            content.Add(new StringContent(dto.CategoryId.ToString()), "CategoryId");
            content.Add(new StringContent(dto.Price.ToString()), "Price");
            content.Add(new StringContent(dto.Stock.ToString()), "Stock");
            content.Add(new StringContent(dto.Discount.ToString()), "Discount");

            content.Add(new StringContent(dto.Description ?? ""), "Description");
            content.Add(new StringContent(dto.Company ?? ""), "Company");

            if (dto.TypeId.HasValue)
                content.Add(new StringContent(dto.TypeId.Value.ToString()), "TypeId");

            if (dto.CpuId.HasValue)
                content.Add(new StringContent(dto.CpuId.Value.ToString()), "CpuId");

            if (dto.ColorId.HasValue)
                content.Add(new StringContent(dto.ColorId.Value.ToString()), "ColorId");

            // ===== MAIN IMAGE KEY (BẮT BUỘC) =====
            content.Add(
                new StringContent(dto.MainImageKey ?? ""),
                "MainImageKey"
            );

            // ===== NEW IMAGES =====
            if (dto.NewImages != null && dto.NewImages.Any())
            {
                foreach (var file in dto.NewImages)
                {
                    if (file == null || file.Length == 0) continue;

                    var stream = file.OpenReadStream();
                    var fileContent = new StreamContent(stream);
                    fileContent.Headers.ContentType =
                        new MediaTypeHeaderValue(file.ContentType);

                    content.Add(fileContent, "NewImages", file.FileName);
                }
            }

            // ===== REMOVE IMAGES =====
            if (dto.RemoveImages != null && dto.RemoveImages.Any())
            {
                foreach (var img in dto.RemoveImages)
                {
                    content.Add(new StringContent(img), "RemoveImages");
                }
            }

            return content;
        }

        private async Task SendAsync(Func<Task<HttpResponseMessage>> action)
        {
            try
            {
                var res = await action();
                var body = await res.Content.ReadAsStringAsync();

                if (!res.IsSuccessStatusCode)
                {
                    throw new Exception($"API ERROR {res.StatusCode}: {body}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ PRODUCT API FAILED");
                Console.WriteLine(ex.Message);
                throw;
            }
        }
    }
}
