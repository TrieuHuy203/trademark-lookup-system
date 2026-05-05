using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;

using Microsoft.Extensions.Configuration;
using System.Text;

namespace IPS.BusinessService.Services
{
    /// <summary>
    /// Service tích hợp VNPay payment gateway
    /// </summary>
    public class VNPayService
    {
        private readonly string _vnpayUrl;
        private readonly string _merchantId;
        private readonly string _secretKey;
        private readonly string _returnUrl;

        public VNPayService(IConfiguration config)
        {
            var vnpayConfig = config.GetSection("VNPay");
            // URL chuẩn sandbox: https://sandbox.vnpayment.vn/paymentv2/vpcpay.html
            _vnpayUrl = vnpayConfig["Url"] ?? "https://sandbox.vnpayment.vn/paymentv2/vpcpay.html";
            _merchantId = vnpayConfig["MerchantId"] ?? "";
            _secretKey = vnpayConfig["SecretKey"] ?? "";
            _returnUrl = vnpayConfig["ReturnUrl"] ?? "";
        }

        /// <summary>
        /// Tạo URL thanh toán VNPay
        /// </summary>
        public string CreatePaymentUrl(long orderId, decimal amount, string orderInfo, string ipAddress)
        {
            var vnpayData = new SortedDictionary<string, string>
            {
                { "vnp_Version", "2.1.0" },
                { "vnp_Command", "pay" },
                { "vnp_TmnCode", _merchantId },
                { "vnp_Amount", ((long)(amount * 100)).ToString() }, // VNPay tính bằng đơn vị nhỏ nhất (100 = 1VND)
                { "vnp_CurrCode", "VND" },
                { "vnp_TxnRef", orderId.ToString() },
                { "vnp_OrderInfo", orderInfo },
                { "vnp_OrderType", "other" },
                { "vnp_Locale", "vn" },
                { "vnp_ReturnUrl", _returnUrl },
                { "vnp_IpAddr", ipAddress },
                { "vnp_CreateDate", DateTime.Now.ToString("yyyyMMddHHmmss") }
            };

            // Tạo query string
            var queryString = BuildQueryString(vnpayData);
            
            // Tạo chữ ký
            var signature = HmacSha512(_secretKey, queryString);
            
            // Tạo URL thanh toán
            return $"{_vnpayUrl}?{queryString}&vnp_SecureHash={signature}";
        }

        /// <summary>
        /// Xác minh callback từ VNPay
        /// </summary>
        public bool VerifyCallback(Dictionary<string, string> vnpayData, out string message)
        {
            message = "";

            try
            {
                // Lấy chữ ký từ response
                if (!vnpayData.TryGetValue("vnp_SecureHash", out var signature))
                {
                    message = "Không tìm thấy chữ ký";
                    return false;
                }

                // Tạo lại query string để verify
                var dataToSign = new SortedDictionary<string, string>(vnpayData);
                dataToSign.Remove("vnp_SecureHash");
                dataToSign.Remove("vnp_SecureHashType");

                var queryString = BuildQueryString(dataToSign);
                var calculatedSignature = HmacSha512(_secretKey, queryString);

                // So sánh chữ ký
                if (!signature.Equals(calculatedSignature, StringComparison.OrdinalIgnoreCase))
                {
                    message = "Chữ ký không hợp lệ";
                    return false;
                }

                // Kiểm tra mã phản hồi
                if (vnpayData.TryGetValue("vnp_ResponseCode", out var responseCode))
                {
                    message = responseCode switch
                    {
                        "00" => "Giao dịch thành công",
                        "01" => "Giao dịch bị từ chối",
                        "02" => "Merchant closed transaction",
                        "04" => "Giao dịch đã bị Skyepay từ chối do liên kết không hợp lệ",
                        "05" => "Nhập sai OTP quá số lần quy định",
                        "06" => "Địa chỉ IP không được phép",
                        "07" => "Vượt quá hạn mức giao dịch",
                        "09" => "Giao dịch không được tìm thấy hoặc đã hết hạn",
                        "10" => "Khách hàng hủy giao dịch",
                        "11" => "Giao dịch bị từ chối do Bank cấu hình",
                        _ => $"Lỗi: {responseCode}"
                    };

                    return responseCode == "00";
                }

                message = "Không có mã phản hồi";
                return false;
            }
            catch (Exception ex)
            {
                message = $"Lỗi xác minh: {ex.Message}";
                return false;
            }
        }

        /// <summary>
        /// Tạo query string từ dictionary
        /// </summary>
        private string BuildQueryString(SortedDictionary<string, string> data)
        {
            var queryPairs = data
                .Where(kvp => !string.IsNullOrEmpty(kvp.Value))
                .Select(kvp => $"{kvp.Key}={Uri.EscapeDataString(kvp.Value)}")
                .ToList();

            return string.Join("&", queryPairs);
        }

        /// <summary>
        /// Tạo HMAC-SHA512 signature
        /// </summary>
        private string HmacSha512(string key, string message)
        {
            var keyBytes = Encoding.UTF8.GetBytes(key);
            var messageBytes = Encoding.UTF8.GetBytes(message);

            using (var hmac = new HMACSHA512(keyBytes))
            {
                var hashBytes = hmac.ComputeHash(messageBytes);
                var hashString = BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
                return hashString;
            }
        }

        /// <summary>
        /// Parse VNPay response từ query string
        /// </summary>
        public static Dictionary<string, string> ParseVNPayResponse(string queryString)
        {
            var result = new Dictionary<string, string>();

            if (string.IsNullOrEmpty(queryString))
                return result;

            var pairs = queryString.Split('&');
            foreach (var pair in pairs)
            {
                var keyValue = pair.Split('=');
                if (keyValue.Length == 2)
                {
                    result[keyValue[0]] = Uri.UnescapeDataString(keyValue[1]);
                }
            }

            return result;
        }
    }
}
