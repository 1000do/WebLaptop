using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Application.Common.DTOs;
using Application.IServices;
using Microsoft.Extensions.Configuration;

namespace Application.Services
{
    public class MomoService : IMomoService
    {
        private readonly IConfiguration _config;
        private readonly HttpClient _httpClient;

        public MomoService(IConfiguration config)
        {
            _config = config;
            _httpClient = new HttpClient();
        }

        public async Task<MomoPaymentResponseDto> CreatePaymentAsync(MomoPaymentRequestDto request)
        {
            var endpoint = _config["MomoAPI:MomoApiUrl"];
            var partnerCode = _config["MomoAPI:PartnerCode"];
            var accessKey = _config["MomoAPI:AccessKey"];
            var secretKey = _config["MomoAPI:SecretKey"];
            var returnUrl = _config["MomoAPI:ReturnUrl"];
            var notifyUrl = _config["MomoAPI:NotifyUrl"];

            var orderId = request.OrderId + "_" + Guid.NewGuid().ToString("N");
            var requestId = Guid.NewGuid().ToString();
            var orderInfo = request.OrderInfo;
            var amountValue = Convert.ToInt64(request.Amount);
            if (amountValue <= 0)
            {
                throw new Exception("Amount must be greater than 0");
            }

            var amount = amountValue.ToString();
            Console.WriteLine("AMOUNT SEND TO MOMO: " + amount);
            var extraData = "";

            // 🔥 SIGNATURE V1 CHUẨN THỨ TỰ
            var rawHash =
                "partnerCode=" + partnerCode +
                "&accessKey=" + accessKey +
                "&requestId=" + requestId +
                "&amount=" + amount +
                "&orderId=" + orderId +
                "&orderInfo=" + orderInfo +
                "&returnUrl=" + returnUrl +
                "&notifyUrl=" + notifyUrl +
                "&extraData=" + extraData;

            var signature = HmacSHA256(rawHash, secretKey);

            var requestBody = new
            {
                partnerCode = partnerCode,
                accessKey = accessKey,
                requestId = requestId,
                amount = amount,
                orderId = orderId,
                orderInfo = orderInfo,
                returnUrl = returnUrl,
                notifyUrl = notifyUrl,
                extraData = extraData,
                requestType = "captureMoMoWallet",
                signature = signature
            };

            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(endpoint, content);
            var responseString = await response.Content.ReadAsStringAsync();

            Console.WriteLine("RAW HASH: " + rawHash);
            Console.WriteLine("MOMO RESPONSE: " + responseString);

            return JsonSerializer.Deserialize<MomoPaymentResponseDto>(
                responseString,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                })!;
        }

        private string HmacSHA256(string input, string key)
        {
            var keyBytes = Encoding.UTF8.GetBytes(key);
            var inputBytes = Encoding.UTF8.GetBytes(input);

            using var hmac = new HMACSHA256(keyBytes);
            var hashBytes = hmac.ComputeHash(inputBytes);

            return BitConverter.ToString(hashBytes)
                .Replace("-", "")
                .ToLower();
        }
    }
}