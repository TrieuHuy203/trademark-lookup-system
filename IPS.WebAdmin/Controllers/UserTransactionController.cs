using IPS.WebAdmin.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Threading.Tasks;
using IPS.BusinessService.Services;

namespace IPS.WebAdmin.Controllers
{
    /// <summary>
    /// Controller xử lý các yêu cầu liên quan đến giao dịch người dùng
    /// </summary>
    public class UserTransactionController : Controller
    {
        private readonly UserTransactionService _userTransactionService;
        private const int DefaultPageSize = 10;

        /// <summary>
        /// Khởi tạo controller với service
        /// </summary>
        /// <param name="userTransactionService">Service xử lý nghiệp vụ giao dịch người dùng</param>
        public UserTransactionController(UserTransactionService userTransactionService)
        {
            _userTransactionService = userTransactionService ?? throw new ArgumentNullException(nameof(userTransactionService));
        }

        /// <summary>
        /// Trang tìm kiếm giao dịch người dùng
        /// </summary>
        /// <param name="filter">Bộ lọc tìm kiếm</param>
        /// <returns>View hiển thị kết quả tìm kiếm</returns>
        [Authorize(Policy = "Permission:UserTransaction.View")]
        public async Task<IActionResult> Search(UserTransactionSearchFilter filter)
        {
            // Đảm bảo filter không null
            if (filter == null)
            {
                filter = new UserTransactionSearchFilter();
            }

            // Đảm bảo pageSize hợp lệ
            if (filter.PageSize <= 0)
            {
                filter.PageSize = DefaultPageSize;
            }

            // Kiểm tra nếu là AJAX request để chỉ trả về partial view
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                // Lấy dữ liệu giao dịch có phân trang và tìm kiếm
                var pagedResult = await _userTransactionService.GetPagedUserTransactionsAsync(
                    filter.PageIndex,
                    filter.PageSize,
                    filter.Id,
                    filter.UserId,
                    filter.Type,
                    filter.DateFrom,
                    filter.DateTo
                );

                // Trả về partial view cho AJAX request
                return PartialView("_List", pagedResult);
            }

            // Truyền filter hiện tại vào ViewBag để có thể sử dụng trong view
            ViewBag.CurrentFilter = filter;

            // Trả về view đầy đủ cho request thông thường (không phải AJAX)
            return View(filter);
        }

        /// <summary>
        /// Hiển thị thông tin chi tiết giao dịch người dùng
        /// </summary>
        /// <param name="id">ID giao dịch cần xem chi tiết</param>
        /// <returns>View hiển thị thông tin chi tiết giao dịch</returns>
        [Authorize(Policy = "Permission:UserTransaction.View")]
        public async Task<IActionResult> Details(long id)
        {
            var transaction = await _userTransactionService.GetUserTransactionByIdAsync(id);
            if (transaction == null)
            {
                return NotFound();
            }
            
            return View(transaction);
        }
        
        /// <summary>
        /// API trả về thông tin chi tiết giao dịch người dùng dạng JSON
        /// </summary>
        /// <param name="id">ID giao dịch cần xem chi tiết</param>
        /// <returns>Thông tin chi tiết giao dịch dạng JSON</returns>
        [HttpGet]
        [Authorize(Policy = "Permission:UserTransaction.View")]
        public async Task<IActionResult> GetDetails(long id)
        {
            var transaction = await _userTransactionService.GetUserTransactionByIdAsync(id);
            if (transaction == null)
            {
                return NotFound();
            }
            
            // Chuyển đổi dữ liệu sang DTO với thông tin đã được định dạng
            var dto = new UserTransactionDetailDto
            {
                Id = transaction.Id,
                UserId = transaction.UserId,
                TimeCreated = transaction.TimeCreated,
                Type = transaction.Type,
                Amount = transaction.Amount,
                AmountBefore = transaction.AmountBefore,
                AmountAfter = transaction.AmountAfter,
                RefId = transaction.RefId.ToString(), // Chuyển đổi từ long sang string
                ExtraData = transaction.ExtraData ?? string.Empty, // Xử lý null
                
                // Định dạng dữ liệu
                TypeName = GetTransactionTypeName(transaction.Type),
                TypeBadgeClass = GetTransactionTypeBadgeClass(transaction.Type),
                FormattedAmount = transaction.Amount.ToString("#,##0") + " VNĐ",
                FormattedAmountBefore = transaction.AmountBefore.ToString("#,##0") + " VNĐ",
                FormattedAmountAfter = transaction.AmountAfter.ToString("#,##0") + " VNĐ"
            };
            
            return Ok(dto);
        }
        
        /// <summary>
        /// Lấy tên loại giao dịch
        /// </summary>
        private string GetTransactionTypeName(byte type)
        {
            return type switch
            {
                1 => "Nạp tiền",
                2 => "Trừ tiền",
                _ => "Khác"
            };
        }
        
        /// <summary>
        /// Lấy class CSS cho badge hiển thị loại giao dịch
        /// </summary>
        private string GetTransactionTypeBadgeClass(byte type)
        {
            return type switch
            {
                1 => "bg-label-success",
                2 => "bg-label-danger",
                _ => "bg-label-secondary"
            };
        }
    }
}
