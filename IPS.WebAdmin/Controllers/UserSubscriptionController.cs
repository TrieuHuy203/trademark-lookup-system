using IPS.WebAdmin.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Threading.Tasks;
using IPS.BusinessService.Services;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using System.Text.RegularExpressions;

namespace IPS.WebAdmin.Controllers
{
    /// <summary>
    /// Controller xử lý các yêu cầu liên quan đến đăng ký gói dịch vụ của người dùng
    /// </summary>
    public class UserSubscriptionController : Controller
    {
        private readonly UserSubscriptionService _userSubscriptionService;
        private readonly IConfiguration _configuration;
        private const int DefaultPageSize = 10;

        /// <summary>
        /// Khởi tạo controller với service
        /// </summary>
        /// <param name="userSubscriptionService">Service xử lý nghiệp vụ đăng ký gói dịch vụ</param>
        public UserSubscriptionController(UserSubscriptionService userSubscriptionService, IConfiguration configuration)
        {
            _userSubscriptionService = userSubscriptionService ?? throw new ArgumentNullException(nameof(userSubscriptionService));
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }

        /// <summary>
        /// Trang tìm kiếm đăng ký gói dịch vụ của người dùng
        /// </summary>
        /// <param name="filter">Bộ lọc tìm kiếm</param>
        /// <returns>View hiển thị kết quả tìm kiếm</returns>
        [Authorize(Policy = "Permission:UserSubscription.View")]
        public async Task<IActionResult> Search(UserSubscriptionSearchFilter filter)
        {
            // Đảm bảo filter không null
            if (filter == null)
            {
                filter = new UserSubscriptionSearchFilter();
            }

            // Đảm bảo pageSize hợp lệ
            if (filter.PageSize <= 0)
            {
                filter.PageSize = DefaultPageSize;
            }

            // Kiểm tra nếu là AJAX request để chỉ trả về partial view
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                // Lấy dữ liệu đăng ký có phân trang và tìm kiếm
                var pagedResult = await _userSubscriptionService.GetPagedUserSubscriptionsAsync(
                    filter.PageIndex,
                    filter.PageSize,
                    filter.Id,
                    filter.UserId,
                    filter.Type,
                    filter.PackageId,
                    filter.Status,
                    filter.StartDateFrom,
                    filter.StartDateTo,
                    filter.EndDateFrom,
                    filter.EndDateTo
                );

                // Trả về partial view cho AJAX request
                return PartialView("_List", pagedResult);
            }

            // Trả về view đầy đủ cho request thông thường (không phải AJAX)
            // Fetch first page server-side so page works even if AJAX is not executed
            var initialResult = await _userSubscriptionService.GetPagedUserSubscriptionsAsync(
                filter.PageIndex <= 0 ? 1 : filter.PageIndex,
                filter.PageSize <= 0 ? DefaultPageSize : filter.PageSize,
                filter.Id,
                filter.UserId,
                filter.Type,
                filter.PackageId,
                filter.Status,
                filter.StartDateFrom,
                filter.StartDateTo,
                filter.EndDateFrom,
                filter.EndDateTo
            );

            ViewBag.PagedResult = initialResult;
            return View(filter);
        }

        /// <summary>
        /// Hiển thị thông tin chi tiết đăng ký gói dịch vụ của người dùng
        /// </summary>
        /// <param name="id">ID đăng ký cần xem chi tiết</param>
        /// <returns>View hiển thị thông tin chi tiết đăng ký</returns>
        [Authorize(Policy = "Permission:UserSubscription.View")]
        public async Task<IActionResult> Details(long id)
        {
            var subscription = await _userSubscriptionService.GetUserSubscriptionByIdAsync(id);
            if (subscription == null)
            {
                return NotFound();
            }
            
            return View(subscription);
        }

        /// <summary>
        /// Lấy thông tin chi tiết đăng ký gói dịch vụ cho modal dialog
        /// </summary>
        /// <param name="id">ID đăng ký cần xem chi tiết</param>
        /// <returns>Dữ liệu DTO dạng JSON của đăng ký để render tại client</returns>
        [Authorize(Policy = "Permission:UserSubscription.View")]
        public async Task<IActionResult> GetDetails(long id)
        {
            // [cursor]: Lấy thông tin chi tiết đăng ký từ service
            var subscription = await _userSubscriptionService.GetUserSubscriptionByIdAsync(id);
            if (subscription == null)
            {
                return NotFound();
            }
            
            // [cursor]: Chuyển đổi entity sang DTO
            var subscriptionDto = new UserSubscriptionDto
            {
                Id = subscription.Id,
                UserId = subscription.UserId,
                PackageId = subscription.PackageId,
                Type = subscription.Type,
                TypeName = GetSubscriptionTypeName(subscription.Type),
                Status = subscription.Status,
                StatusName = GetSubscriptionStatusName(subscription.Status),
                StatusBadgeClass = GetStatusBadgeClass(subscription.Status),
                NumberOfSharedUsers = subscription.NumberOfSharedUsers,
                StartDate = subscription.StartDate,
                EndDate = subscription.EndDate,
                TimeCreated = subscription.TimeCreated,
                TimeActived = subscription.TimeActived,
                TimePayment = subscription.TimePayment,
                TimeCancelled = subscription.TimeCancelled,
                TotalAmountOriginal = subscription.TotalAmountOriginal,
                DiscountAmount = subscription.DiscountAmount,
                VoucherCodeId = subscription.VoucherCodeId,
                VoucherDiscountAmount = subscription.VoucherDiscountAmount,
                TotalAmount = subscription.TotalAmount,
                PaymentRefId = subscription.PaymentRefId,
                HistoryLogs = subscription.HistoryLogs
            };
            
            // [cursor]: Thêm thông tin người dùng nếu có
            if (subscription.User != null)
            {
                subscriptionDto.User = new UserInfoDto
                {
                    Id = subscription.User.Id,
                    FirstName = subscription.User.FirstName,
                    LastName = subscription.User.LastName,
                    Email = subscription.User.Email
                };
            }
            
            // [cursor]: Trả về DTO dạng JSON
            return Json(subscriptionDto);
        }

        /// <summary>
        /// Debug endpoint: trả tổng số bản ghi và một vài mẫu rows.
        /// Truy cập: /UserSubscription/DebugDb
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> DebugDb()
        {
            // Lấy 5 bản ghi đầu (không lọc) và tổng số bản ghi
            var pagedResult = await _userSubscriptionService.GetPagedUserSubscriptionsAsync(
                pageIndex: 1,
                pageSize: 5,
                id: null,
                userId: null,
                type: null,
                packageId: null,
                status: null,
                startDateFrom: null,
                startDateTo: null,
                endDateFrom: null,
                endDateTo: null
            );

            var sample = new System.Collections.Generic.List<object>();
            if (pagedResult?.Data != null)
            {
                foreach (var s in pagedResult.Data)
                {
                    sample.Add(new {
                        s.Id,
                        s.UserId,
                        s.PackageId,
                        s.Status,
                        StartDate = s.StartDate?.ToString("o"),
                        EndDate = s.EndDate?.ToString("o")
                    });
                }
            }

            // Include masked connection string for diagnosis
            var conn = _configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
            // Mask password for safety
            var masked = Regex.Replace(conn, "(Password=)([^;]+)", "$1***", RegexOptions.IgnoreCase);

            return Json(new { Total = pagedResult?.TotalItems ?? 0, Sample = sample, Connection = masked });
        }
        
        #region Helper Methods
        
        // [cursor]: Hàm lấy tên loại đăng ký
        private string GetSubscriptionTypeName(byte type)
        {
            switch (type)
            {
                case 1:
                    return "Gói thường";
                case 2:
                    return "Gói cao cấp";
                case 3:
                    return "Gói doanh nghiệp";
                case 4:
                    return "Gói trải nghiệm";
                case 5:
                    return "Gói đặc biệt";
                default:
                    return "Chưa xác định";
            }
        }

        // [cursor]: Hàm lấy tên trạng thái đăng ký
        private string GetSubscriptionStatusName(byte status)
        {
            switch (status)
            {
                case 1:
                    return "Đã tạo";
                case 2:
                    return "Đã thanh toán";
                case 3:
                    return "Đang hoạt động";
                case 4:
                    return "Đã hết hạn";
                case 5:
                    return "Đã hủy";
                default:
                    return "Chưa xác định";
            }
        }

        // [cursor]: Hàm lấy class badge cho trạng thái
        private string GetStatusBadgeClass(byte status)
        {
            switch (status)
            {
                case 1:
                    return "bg-label-primary";
                case 2:
                    return "bg-label-success";
                case 3:
                    return "bg-label-info";
                case 4:
                    return "bg-label-warning";
                case 5:
                    return "bg-label-danger";
                default:
                    return "bg-label-secondary";
            }
        }
        
        #endregion
    }
}
