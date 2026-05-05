using IPS.BusinessService.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Threading.Tasks;
using IPS.WebAdmin.Models;
using IPS.WebAdmin.DTOs;

namespace IPS.WebAdmin.Controllers
{
    public class UserSubscriptionSummaryController : Controller
    {
        private readonly UserSubscriptionSummaryService _userSubscriptionSummaryService;
        private const int DefaultPageSize = 10;

        /// <summary>
        /// [windsurf]: Khởi tạo controller với service
        /// </summary>
        /// <param name="userSubscriptionSummaryService">Service xử lý nghiệp vụ thông tin đăng ký gói người dùng</param>
        public UserSubscriptionSummaryController(UserSubscriptionSummaryService userSubscriptionSummaryService)
        {
            _userSubscriptionSummaryService = userSubscriptionSummaryService;
        }

        /// <summary>
        /// [windsurf]: Hiển thị danh sách thông tin đăng ký gói người dùng có phân trang và tìm kiếm
        /// </summary>
        /// <param name="filter">Các điều kiện tìm kiếm</param>
        /// <returns>View hiển thị danh sách thông tin đăng ký gói người dùng có phân trang và lọc theo các tiêu chí</returns>
        [Authorize(Policy = "Permission:UserSubscriptionSummary.View")]
        public async Task<IActionResult> Search(UserSubscriptionSummarySearchFilter filter)
        {
            // [windsurf]: Kiểm tra nếu là AJAX request
            if (Request.Method == "GET" && Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                // [windsurf]: Lấy dữ liệu thông tin đăng ký gói người dùng có phân trang và tìm kiếm
                var pagedResult = await _userSubscriptionSummaryService.GetPagedUserSubscriptionSummariesAsync(
                    filter.PageIndex, 
                    filter.PageSize, 
                    filter.UserId, 
                    filter.PackageId, 
                    filter.DateFrom, 
                    filter.DateTo);

                // [windsurf]: Trả về partial view cho AJAX request
                return PartialView("_List", pagedResult);
            }

            // [windsurf]: Trả về view đầy đủ cho request thông thường (không phải AJAX)
            return View();
        }

        /// <summary>
        /// [windsurf]: Hiển thị thông tin chi tiết đăng ký gói của người dùng
        /// </summary>
        /// <param name="userId">ID của người dùng</param>
        /// <param name="packageId">ID của gói đăng ký</param>
        /// <returns>View hiển thị thông tin chi tiết đăng ký gói người dùng</returns>
        [Authorize(Policy = "Permission:UserSubscriptionSummary.View")]
        public async Task<IActionResult> Details(int userId, int packageId)
        {
            var subscription = await _userSubscriptionSummaryService.GetUserSubscriptionSummaryByIdAsync(userId, packageId);
            if (subscription == null)
            {
                return NotFound();
            }
            return View(subscription);
        }
        
        /// <summary>
        /// [windsurf]: API endpoint để lấy thông tin chi tiết đăng ký gói người dùng dạng DTO
        /// </summary>
        /// <param name="userId">ID của người dùng</param>
        /// <param name="packageId">ID của gói đăng ký</param>
        /// <returns>Thông tin chi tiết đăng ký gói người dùng dạng DTO</returns>
        [HttpGet]
        [Authorize(Policy = "Permission:UserSubscriptionSummary.View")]
        public async Task<IActionResult> GetUserSubscriptionSummaryDTO(int userId, int packageId)
        {
            try 
            {
                var subscription = await _userSubscriptionSummaryService.GetUserSubscriptionSummaryByIdAsync(userId, packageId);
                if (subscription == null)
                {
                    return NotFound();
                }
                
                // [windsurf]: Chuyển đổi từ entity sang DTO
                var subscriptionDTO = new UserSubscriptionSummaryDTO
                {
                    UserId = subscription.UserId,
                    UserEmail = subscription.User?.Email ?? "Không có thông tin",
                    UserFullName = subscription.User != null ? 
                        $"{subscription.User.FirstName} {subscription.User.LastName}".Trim() : 
                        "Không có thông tin",
                    PackageId = subscription.PackageId,
                    PackageName = "Gói dịch vụ " + subscription.PackageId, // Cần lấy tên gói từ service khác nếu cần
                    EndDate = subscription.EndDate,
                    NumberOfSharedUsers = subscription.NumberOfSharedUsers,
                    TimeCreated = subscription.TimeCreated,
                    TimeUpdated = subscription.TimeUpdated
                };
                
                return Ok(subscriptionDTO);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi khi lấy thông tin đăng ký gói người dùng: " + ex.Message });
            }
        }
    }
}
