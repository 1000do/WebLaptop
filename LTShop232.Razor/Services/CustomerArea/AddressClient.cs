using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Http;
using LTShop232.Razor.VMs;

namespace LTShop232.Razor.Services.CustomerArea
{
    public class AddressClient
    {
        private readonly HttpClient _http;
        private readonly IHttpContextAccessor _contextAccessor;

        public AddressClient(ApiClient api, IHttpContextAccessor contextAccessor)
        {
            _http = api.Http;
            _contextAccessor = contextAccessor;
        }

        private void AttachToken()
        {
            var token = _contextAccessor.HttpContext?
                .Session.GetString("JwtToken");

            if (!string.IsNullOrEmpty(token))
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }

        // =============================
        // LẤY ADDRESS CỦA USER ĐANG LOGIN
        // =============================
        public async Task<List<AddressVm>> GetAddressesAsync()
        {
            AttachToken();

            var result = await _http
                .GetFromJsonAsync<List<AddressVm>>("api/address/my-addresses");

            return result ?? new List<AddressVm>();
        }

        // =============================
        // CREATE
        // =============================
        public async Task<bool> CreateAsync(string detail)
        {
            AttachToken();

            var res = await _http.PostAsJsonAsync("api/address",
                new { detailAddress = detail });

            return res.IsSuccessStatusCode;
        }

        // =============================
        // UPDATE
        // =============================
        public async Task<bool> UpdateAsync(int id, string detail)
        {
            AttachToken();

            var res = await _http.PutAsJsonAsync("api/address",
                new { addressId = id, detailAddress = detail });

            return res.IsSuccessStatusCode;
        }

        // =============================
        // DELETE
        // =============================
        public async Task DeleteAsync(int id)
        {
            AttachToken();
            await _http.DeleteAsync($"api/address/{id}");
        }

        // =============================
        // GET ONE
        // =============================
        public async Task<AddressVm?> GetOneAsync(int addressId)
        {
            AttachToken();

            return await _http
                .GetFromJsonAsync<AddressVm>($"api/address/{addressId}");
        }
    }
}