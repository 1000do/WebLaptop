    using LTShop232.Razor.VMs;
    using Microsoft.AspNetCore.Http;
    using System.Net.Http.Headers;
    using System.Net.Http.Json;

namespace LTShop232.Razor.Services.CustomerArea
{
    public class OrderClient
    {
        private readonly HttpClient _http;
        private readonly IHttpContextAccessor _contextAccessor;

        public OrderClient(ApiClient api, IHttpContextAccessor contextAccessor)
        {
            _http = api.Http;
            _contextAccessor = contextAccessor;
        }

        // ==========================================
        // Gắn JWT token trước mỗi request
        // ==========================================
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

        // ==========================================
        // 1️⃣ Lấy danh sách đơn của user
        // GET: api/order/my-orders
        // ==========================================
        public async Task<List<OrderVm>> GetMyOrdersAsync()
        {
            try
            {
                var token = _contextAccessor.HttpContext?
                    .Session.GetString("JwtToken");

                var request = new HttpRequestMessage(
                    HttpMethod.Get,
                    "api/order/my-orders");

                if (!string.IsNullOrEmpty(token))
                {
                    request.Headers.Authorization =
                        new AuthenticationHeaderValue("Bearer", token);
                }

                var response = await _http.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine("STATUS CODE: " + response.StatusCode);
                    return new List<OrderVm>();
                }

                var data = await response
                    .Content.ReadFromJsonAsync<List<OrderVm>>();

                return data ?? new List<OrderVm>();
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR: " + ex.Message);
                return new List<OrderVm>();
            }
        }

        // ==========================================
        // 2️⃣ Lấy chi tiết đơn hàng
        // GET: api/order/{id}
        // ==========================================
        public async Task<OrderVm?> GetOrderDetailAsync(int orderId)
        {
            try
            {
                AttachToken();

                var response = await _http.GetAsync($"api/order/{orderId}");

                Console.WriteLine("STATUS: " + response.StatusCode);

                if (!response.IsSuccessStatusCode)
                    return null;

                return await response.Content.ReadFromJsonAsync<OrderVm>();
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR: " + ex.Message);
                return null;
            }
        }
        // ==========================================
        // 3️⃣ Checkout tạo đơn
        // POST: api/order/checkout
        // ==========================================
        public async Task<ResponseVm?> CheckoutAsync(CheckoutVm model)
        {
            try
            {
                AttachToken();

                var dto = new
                {
                    AddressId = model.AddressId,
                    Note = model.Note
                };

                var response = await _http.PostAsJsonAsync("api/order/checkout", dto);

                if (!response.IsSuccessStatusCode)
                    return null;

                return await response.Content.ReadFromJsonAsync<ResponseVm>();
            }
            catch
            {
                return null;
            }
        }

        // ==========================================
        // 4️⃣ Hủy đơn (Nếu API bạn có)
        // DELETE: api/order/{id}
        // ==========================================
      


        public async Task<bool> CancelOrderAsync(int orderId)
        {
            try
            {
                AttachToken();
                var response = await _http.DeleteAsync($"api/order/{orderId}");
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }
        //public async Task<string?> CreateMomoPaymentAsync(int orderId)
        //{
        //    try
        //    {
        //        var token = _contextAccessor.HttpContext?
        //            .Session.GetString("JwtToken");

        //        var request = new HttpRequestMessage(
        //            HttpMethod.Post,
        //            $"api/payment/momo/{orderId}");

        //        if (!string.IsNullOrEmpty(token))
        //        {
        //            request.Headers.Authorization =
        //                new AuthenticationHeaderValue("Bearer", token);
        //        }

        //        var response = await _http.SendAsync(request);

        //        Console.WriteLine("MOMO STATUS: " + response.StatusCode);

        //        if (!response.IsSuccessStatusCode)
        //            return null;

        //        var data = await response.Content
        //            .ReadFromJsonAsync<MomoPayUrlVm>();

        //        Console.WriteLine("PAY URL: " + data?.PayUrl);

        //        return data?.PayUrl;
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine("MOMO ERROR: " + ex.Message);
        //        return null;
        //    }
        //}





        public async Task<string?> CreateVnpayPaymentAsync(int orderId)
        {
            try
            {
                var token = _contextAccessor.HttpContext?
                    .Session.GetString("JwtToken");

                var request = new HttpRequestMessage(
                    HttpMethod.Post,
                    $"api/payment/vnpay/{orderId}");

                if (!string.IsNullOrEmpty(token))
                {
                    request.Headers.Authorization =
                        new AuthenticationHeaderValue("Bearer", token);
                }

                var response = await _http.SendAsync(request);

                Console.WriteLine("VNPAY STATUS: " + response.StatusCode);

                if (!response.IsSuccessStatusCode)
                    return null;

                var data = await response.Content
                    .ReadFromJsonAsync<VnpayPayUrlVm>();

                Console.WriteLine("PAY URL: " + data?.PayUrl);

                return data?.PayUrl;
            }
            catch (Exception ex)
            {
                Console.WriteLine("VNPAY ERROR: " + ex.Message);
                return null;
            }
        }
    }
}