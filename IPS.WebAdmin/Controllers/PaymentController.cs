using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using IPS.BusinessService.Interfaces;
using IPS.BusinessService.Services;
using System.Security.Claims;

namespace IPS.WebAdmin.Controllers
{
    /// <summary>
    /// Controller xử lý thanh toán gói dịch vụ
    /// </summary>
    public class PaymentController : Controller
    {
        private readonly PaymentService _paymentService;
        private readonly VNPayService _vnpayService;
        private readonly IUserService _userService;

        public PaymentController(PaymentService paymentService, VNPayService vnpayService, IUserService userService)
        {
            _paymentService = paymentService ?? throw new ArgumentNullException(nameof(paymentService));
            _vnpayService = vnpayService ?? throw new ArgumentNullException(nameof(vnpayService));
            _userService = userService ?? throw new ArgumentNullException(nameof(userService));
        }

        /// <summary>
        /// Xử lý checkout - nhận form từ modal pricelist
        /// </summary>
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Checkout([FromBody] CheckoutRequest request)
        {
            if (request == null)
            {
                return BadRequest(new { success = false, message = "Dữ liệu không hợp lệ" });
            }

            // Lấy User ID từ Claims
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier) 
                ?? User.FindFirst("sub") 
                ?? User.FindFirst("userId");
            
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                return Unauthorized(new { success = false, message = "Không xác định được người dùng" });
            }

            // Validate dữ liệu
            if (request.PackageId <= 0 || string.IsNullOrEmpty(request.PaymentMethod))
            {
                return BadRequest(new { success = false, message = "Thông tin gói hoặc phương thức thanh toán không hợp lệ" });
            }

            // Nếu dùng VNPay, redirect đến trang thanh toán VNPay
            if (request.PaymentMethod == "vnpay")
            {
                return await ProcessVNPayCheckout(userId, request);
            }

            // Xử lý các phương thức khác (Credit Card, Bank Transfer, MoMo, ZaloPay)
            var result = await _paymentService.ProcessCheckoutAsync(
                userId: userId,
                packageId: request.PackageId,
                paymentMethod: request.PaymentMethod,
                fullName: request.FullName,
                email: request.Email,
                phone: request.Phone,
                company: request.Company
            );

            if (result.Success)
            {
                return Ok(new 
                { 
                    success = true, 
                    message = result.Message,
                    transactionId = result.TransactionId,
                    amount = result.Amount
                });
            }
            else
            {
                return BadRequest(new { success = false, message = result.Message });
            }
        }

        /// <summary>
        /// Xử lý thanh toán VNPay - tạo URL thanh toán
        /// </summary>
        private async Task<IActionResult> ProcessVNPayCheckout(int userId, CheckoutRequest request)
        {
            try
            {
                // Tạo order ID từ user ID + timestamp
                var orderId = long.Parse($"{userId}{DateTime.Now:HHmmss}");
                
                // Lấy IP của khách hàng
                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";

                // Lưu thông tin order tạm thời vào Session
                var orderInfo = new 
                { 
                    packageId = request.PackageId,
                    userId = userId,
                    fullName = request.FullName,
                    email = request.Email,
                    phone = request.Phone,
                    company = request.Company,
                    paymentMethod = request.PaymentMethod,
                    amount = request.Amount
                };

                HttpContext.Session.SetString($"PaymentOrder_{orderId}", System.Text.Json.JsonSerializer.Serialize(orderInfo));

                // Tạo URL thanh toán VNPay
                var vnpayUrl = _vnpayService.CreatePaymentUrl(
                    orderId: orderId,
                    amount: request.Amount,
                    orderInfo: $"Mua gói dịch vụ - {request.FullName}",
                    ipAddress: ipAddress
                );

                return Ok(new 
                { 
                    success = true, 
                    message = "Chuyển hướng đến VNPay",
                    paymentUrl = vnpayUrl,
                    redirectToVNPay = true
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        /// <summary>
        /// Callback từ VNPay sau khi user thanh toán
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> VNPayReturn()
        {
            try
            {
                // Parse VNPay response từ query string
                var vnpayData = new Dictionary<string, string>();
                foreach (var item in Request.Query)
                {
                    vnpayData[item.Key] = item.Value.ToString();
                }

                // Xác minh callback
                if (!_vnpayService.VerifyCallback(vnpayData, out var message))
                {
                    return BadRequest(new { success = false, message = message });
                }

                // Lấy Order ID
                if (!vnpayData.TryGetValue("vnp_TxnRef", out var orderIdStr) || !long.TryParse(orderIdStr, out var orderId))
                {
                    return BadRequest(new { success = false, message = "Order ID không hợp lệ" });
                }

                // Lấy thông tin order từ Session
                var orderInfoJson = HttpContext.Session.GetString($"PaymentOrder_{orderId}");
                if (string.IsNullOrEmpty(orderInfoJson))
                {
                    return BadRequest(new { success = false, message = "Không tìm thấy thông tin đơn hàng" });
                }

                var orderInfo = System.Text.Json.JsonSerializer.Deserialize<dynamic>(orderInfoJson);
                
                // Xác minh giao dịch thành công
                if (vnpayData.TryGetValue("vnp_ResponseCode", out var responseCode) && responseCode == "00")
                {
                    // Lưu giao dịch vào database
                    var paymentResult = await _paymentService.ProcessCheckoutAsync(
                        userId: (int)(object)orderInfo.GetProperty("userId").GetInt32(),
                        packageId: (int)(object)orderInfo.GetProperty("packageId").GetInt32(),
                        paymentMethod: "vnpay",
                        fullName: orderInfo.GetProperty("fullName").GetString() ?? "",
                        email: orderInfo.GetProperty("email").GetString() ?? "",
                        phone: orderInfo.GetProperty("phone").GetString() ?? "",
                        company: orderInfo.GetProperty("company").GetString()
                    );

                    if (paymentResult.Success)
                    {
                        // Xóa order khỏi Session
                        HttpContext.Session.Remove($"PaymentOrder_{orderId}");

                        // Chuyển hướng đến trang thành công
                        return Redirect($"/Payment/Success?transactionId={paymentResult.TransactionId}");
                    }
                }

                // Chuyển hướng đến trang lỗi
                return Redirect($"/Payment/Failed?message={Uri.EscapeDataString(message)}");
            }
            catch (Exception ex)
            {
                return Redirect($"/Payment/Failed?message={Uri.EscapeDataString(ex.Message)}");
            }
        }

        /// <summary>
        /// Trang thành công thanh toán
        /// </summary>
        [HttpGet]
        public IActionResult Success(long transactionId)
        {
            return View(new PaymentResultViewModel 
            { 
                IsSuccess = true, 
                Message = "Thanh toán thành công", 
                TransactionId = transactionId 
            });
        }

        /// <summary>
        /// Trang lỗi thanh toán
        /// </summary>
        [HttpGet]
        public IActionResult Failed(string message)
        {
            return View("Success", new PaymentResultViewModel 
            { 
                IsSuccess = false, 
                Message = message ?? "Thanh toán thất bại"
            });
        }

        /// <summary>
        /// Hiển thị lịch sử thanh toán của user
        /// </summary>
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> History()
        {
            // Lấy User ID từ Claims
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier) 
                ?? User.FindFirst("sub") 
                ?? User.FindFirst("userId");
            
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                return Unauthorized();
            }

            var history = await _paymentService.GetUserPaymentHistoryAsync(userId);
            return View(history);
        }

        /// <summary>
        /// Lấy profile của user đang đăng nhập để auto-fill form thanh toán
        /// </summary>
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Profile()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)
                ?? User.FindFirst("sub")
                ?? User.FindFirst("userId");

            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                return Unauthorized(new { success = false, message = "Không xác định được người dùng" });
            }

            var user = await _userService.GetUserByIdAsync(userId);
            if (user == null)
            {
                return NotFound(new { success = false, message = "Không tìm thấy người dùng" });
            }

            return Ok(new
            {
                success = true,
                fullName = $"{user.FirstName} {user.LastName}".Trim(),
                email = user.Email,
                phone = "", // chưa có trường phone trong UserIpss
                company = user.LogoCompanyPhoto // tạm dùng nếu lưu tên công ty, nếu không sẽ để trống
            });
        }
    }

    /// <summary>
    /// Model request từ checkout form
    /// </summary>
    public class CheckoutRequest
    {
        public int PackageId { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? Company { get; set; }
        public decimal Amount { get; set; }
    }

    /// <summary>
    /// Model kết quả thanh toán
    /// </summary>
    public class PaymentResultViewModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
        public long TransactionId { get; set; }
    }
}
