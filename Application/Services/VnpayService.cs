using Application.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Web;

public class VnpayService : IPaymentService
{
    private readonly IConfiguration _config;

    public VnpayService(IConfiguration config)
    {
        _config = config;
    }

    public string CreatePaymentUrl(int orderId, decimal amount)
    {
        string tmnCode = _config["VNPAY:TmnCode"];
        string hashSecret = _config["VNPAY:HashSecret"];
        string baseUrl = _config["VNPAY:BaseUrl"];
        string returnUrl = _config["VNPAY:ReturnUrl"];

        var vnp_Params = new SortedDictionary<string, string>();
        var vnTime = DateTime.Now;

        vnp_Params.Add("vnp_Version", "2.1.0");
        vnp_Params.Add("vnp_Command", "pay");
        vnp_Params.Add("vnp_TmnCode", tmnCode);
        vnp_Params.Add("vnp_Amount", ((long)(amount * 100)).ToString());
        vnp_Params.Add("vnp_CreateDate", vnTime.ToString("yyyyMMddHHmmss"));
        vnp_Params.Add("vnp_CurrCode", "VND");
        vnp_Params.Add("vnp_IpAddr", "127.0.0.1");
        vnp_Params.Add("vnp_Locale", "vn");
        vnp_Params.Add("vnp_OrderInfo", "Thanh toan don hang " + orderId);
        vnp_Params.Add("vnp_OrderType", "other");
        vnp_Params.Add("vnp_ReturnUrl", returnUrl);
        vnp_Params.Add("vnp_TxnRef", orderId.ToString());
        vnp_Params.Add("vnp_ExpireDate", vnTime.AddMinutes(15).ToString("yyyyMMddHHmmss"));

        StringBuilder data = new StringBuilder();
        foreach (KeyValuePair<string, string> kv in vnp_Params)
        {
            if (!string.IsNullOrEmpty(kv.Value))
            {
                data.Append(WebUtility.UrlEncode(kv.Key) + "=" + WebUtility.UrlEncode(kv.Value) + "&");
            }
        }

        string rawData = data.ToString().Remove(data.Length - 1);
        string secureHash = HmacSHA512(hashSecret, rawData);

        return baseUrl + "?" + rawData + "&vnp_SecureHash=" + secureHash;
    }

    public bool VerifyPayment(IQueryCollection query)
    {
        string hashSecret = _config["VNPAY:HashSecret"];
        var vnpayData = query.Where(k => k.Key.StartsWith("vnp_")).ToDictionary(k => k.Key, v => v.Value.ToString());

        string vnp_SecureHash = query["vnp_SecureHash"];
        if (vnpayData.ContainsKey("vnp_SecureHashType")) vnpayData.Remove("vnp_SecureHashType");
        if (vnpayData.ContainsKey("vnp_SecureHash")) vnpayData.Remove("vnp_SecureHash");

        // Sắp xếp dữ liệu theo alphabe
        var sortedData = new SortedDictionary<string, string>(vnpayData);
        StringBuilder data = new StringBuilder();
        foreach (KeyValuePair<string, string> kv in sortedData)
        {
            if (!string.IsNullOrEmpty(kv.Value))
            {
                data.Append(WebUtility.UrlEncode(kv.Key) + "=" + WebUtility.UrlEncode(kv.Value) + "&");
            }
        }

        string rawData = data.ToString().Remove(data.Length - 1);
        string checkHash = HmacSHA512(hashSecret, rawData);

        // So sánh chữ ký tính toán được với chữ ký VNPay gửi về (viết hoa)
        return vnp_SecureHash.Equals(checkHash, StringComparison.InvariantCultureIgnoreCase)
               && query["vnp_ResponseCode"] == "00";
    }

    private string HmacSHA512(string key, string inputData)
    {
        var keyBytes = Encoding.UTF8.GetBytes(key);
        var inputBytes = Encoding.UTF8.GetBytes(inputData);
        using var hmac = new HMACSHA512(keyBytes);
        var hashBytes = hmac.ComputeHash(inputBytes);

        // CHỈNH SỬA QUAN TRỌNG: Phải dùng ToUpper()
        return BitConverter.ToString(hashBytes).Replace("-", "").ToUpper();
    }
}