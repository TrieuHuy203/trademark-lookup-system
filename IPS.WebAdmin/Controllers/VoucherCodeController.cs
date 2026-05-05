using IPS.BusinessService.Services;
using IPS.WebAdmin.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using IPS.DomainEntities.Security;
using IPS.WebAdmin.Auth;

namespace IPS.WebAdmin.Controllers
{
    /// <summary>
    /// Controller xử lý các yêu cầu liên quan đến mã voucher
    /// </summary>
    [HasPermission(AppPermission.Voucher_View)]
    public class VoucherCodeController : Controller
    {
        private readonly VoucherCodeService _voucherCodeService;
        private const int DefaultPageSize = 10;

        /// <summary>
        /// Khởi tạo controller với service
        /// </summary>
        /// <param name="voucherCodeService">Service xử lý nghiệp vụ mã voucher</param>
        public VoucherCodeController(VoucherCodeService voucherCodeService)
        {
            _voucherCodeService = voucherCodeService ?? throw new ArgumentNullException(nameof(voucherCodeService));
        }

        /// <summary>
        /// Hiển thị danh sách mã voucher có phân trang và tìm kiếm
        /// </summary>
        /// <param name="filter">Bộ lọc tìm kiếm</param>
        /// <returns>View hiển thị danh sách mã voucher có phân trang và lọc theo các tiêu chí</returns>
        public async Task<IActionResult> Search(VoucherCodeSearchFilter filter)
        {
            // Kiểm tra nếu là AJAX request
            if (Request.Method == "GET" && Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                // Lấy dữ liệu mã voucher có phân trang và tìm kiếm
                var pagedResult = await _voucherCodeService.GetPagedVoucherCodesAsync(
                    filter.PageIndex, 
                    filter.PageSize, 
                    filter.Id, 
                    filter.Code, 
                    filter.DiscountType, 
                    filter.Status, 
                    filter.StartDateFrom, 
                    filter.StartDateTo, 
                    filter.EndDateFrom, 
                    filter.EndDateTo);

                // Trả về partial view cho AJAX request
                return PartialView("_List", pagedResult);
            }

            // Trả về view đầy đủ cho request thông thường (không phải AJAX)
            return View();
        }

        /// <summary>
        /// Hiển thị thông tin chi tiết của mã voucher
        /// </summary>
        /// <param name="id">ID của mã voucher</param>
        /// <returns>View hiển thị thông tin chi tiết mã voucher</returns>
        public async Task<IActionResult> Details(int id)
        {
            var voucherCode = await _voucherCodeService.GetVoucherCodeByIdAsync(id);
            if (voucherCode == null)
            {
                return NotFound();
            }
            return View(voucherCode);
        }
        
        /// <summary>
        /// Lấy thông tin chi tiết mã voucher cho modal dialog
        /// </summary>
        /// <param name="id">ID của mã voucher</param>
        /// <returns>Dữ liệu DTO dạng JSON của mã voucher</returns>
        public async Task<IActionResult> GetDetails(int id)
        {
            // [windsurf]: Lấy thông tin chi tiết mã voucher từ service
            var voucherCode = await _voucherCodeService.GetVoucherCodeByIdAsync(id);
            if (voucherCode == null)
            {
                return NotFound();
            }
            
            // [windsurf]: Chuyển đổi entity sang DTO
            var voucherCodeDto = new VoucherCodeDto
            {
                Id = voucherCode.Id,
                Code = voucherCode.Code ?? string.Empty,
                DiscountType = voucherCode.DiscountType,
                DiscountTypeName = GetDiscountTypeName(voucherCode.DiscountType),
                DiscountValue = voucherCode.DiscountValue,
                DiscountValueFormatted = FormatDiscountValue(voucherCode.DiscountType, voucherCode.DiscountValue),
                StartDate = voucherCode.StartDate,
                EndDate = voucherCode.EndDate,
                Status = voucherCode.Status,
                StatusName = GetStatusName(voucherCode.Status),
                StatusBadgeClass = GetStatusBadgeClass(voucherCode.Status),
                TotalQuantity = voucherCode.TotalQuantity,
                UsedQuantity = voucherCode.UsedQuantity,
                TimeCreated = voucherCode.TimeCreated,
                PackageTypeJsonArray = voucherCode.PackageTypeJsonArray ?? string.Empty
            };
            
            // [windsurf]: Trả về DTO dạng JSON
            return Json(voucherCodeDto);
        }

        /// <summary>
        /// Hiển thị form tạo mã voucher
        /// </summary>
        [HasPermission(AppPermission.Voucher_Create)]
        [HttpGet]
        public IActionResult Create()
        {
            var model = new VoucherCodeDto
            {
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(30),
                DiscountType = 1,
                Status = 1,
                TotalQuantity = 0,
                DiscountValue = 0
            };
            return View(model);
        }

        /// <summary>
        /// Xử lý POST tạo mã voucher
        /// </summary>
        [HasPermission(AppPermission.Voucher_Create)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(VoucherCodeDto model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var entity = new IPS.DomainEntities.SHTT.VoucherCode
                {
                    Code = model.Code ?? string.Empty,
                    DiscountType = model.DiscountType ?? 1,
                    DiscountValue = model.DiscountValue,
                    StartDate = model.StartDate,
                    EndDate = model.EndDate,
                    Status = (byte)(model.Status ?? 1),
                    TotalQuantity = model.TotalQuantity ?? 0,
                    PackageTypeJsonArray = model.PackageTypeJsonArray
                };

                await _voucherCodeService.CreateAsync(entity);
                TempData["Success"] = "Tạo mã voucher thành công";
                return RedirectToAction("Search");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                TempData["Error"] = ex.Message;
                return View(model);
            }
        }

        /// <summary>
        /// Hiển thị form chỉnh sửa mã voucher
        /// </summary>
        [HasPermission(AppPermission.Voucher_Edit)]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var entity = await _voucherCodeService.GetVoucherCodeByIdAsync(id);
            if (entity == null) return NotFound();

            var model = new VoucherCodeDto
            {
                Id = entity.Id,
                Code = entity.Code,
                DiscountType = entity.DiscountType,
                DiscountValue = entity.DiscountValue,
                StartDate = entity.StartDate,
                EndDate = entity.EndDate,
                Status = entity.Status,
                TotalQuantity = entity.TotalQuantity,
                UsedQuantity = entity.UsedQuantity,
                PackageTypeJsonArray = entity.PackageTypeJsonArray,
                TimeCreated = entity.TimeCreated
            };
            return View(model);
        }

        /// <summary>
        /// Xử lý POST cập nhật mã voucher
        /// </summary>
        [HasPermission(AppPermission.Voucher_Edit)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(VoucherCodeDto model)
        {
            if (!ModelState.IsValid) return View(model);

            try
            {
                var entity = new IPS.DomainEntities.SHTT.VoucherCode
                {
                    Id = model.Id,
                    Code = model.Code ?? string.Empty,
                    DiscountType = model.DiscountType ?? 1,
                    DiscountValue = model.DiscountValue,
                    StartDate = model.StartDate,
                    EndDate = model.EndDate,
                    Status = (byte)(model.Status ?? 1),
                    TotalQuantity = model.TotalQuantity ?? 0,
                    PackageTypeJsonArray = model.PackageTypeJsonArray
                };

                await _voucherCodeService.UpdateAsync(entity);
                TempData["Success"] = "Cập nhật mã voucher thành công";
                return RedirectToAction("Search");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                TempData["Error"] = ex.Message;
                return View(model);
            }
        }

        /// <summary>
        /// Xóa mã voucher (POST)
        /// </summary>
        [HasPermission(AppPermission.Voucher_Delete)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _voucherCodeService.DeleteAsync(id);
                TempData["Success"] = "Xóa mã voucher thành công";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction("Search");
        }

        /// <summary>
        /// Chuyển trạng thái voucher: nếu đang Active thì Disable, nếu Inactive thì Enable
        /// </summary>
        [HasPermission(AppPermission.Voucher_Edit)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            try
            {
                var entity = await _voucherCodeService.GetVoucherCodeByIdAsync(id);
                if (entity == null) throw new InvalidOperationException("Voucher not found");

                // 1 = Active
                if (entity.Status == 1)
                {
                    await _voucherCodeService.DisableAsync(id);
                    TempData["Success"] = "Vô hiệu hóa voucher thành công";
                }
                else
                {
                    await _voucherCodeService.EnableAsync(id);
                    TempData["Success"] = "Kích hoạt voucher thành công";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction("Search");
        }
        
        #region Helper Methods
        
        // [windsurf]: Hàm lấy tên loại giảm giá
        private string GetDiscountTypeName(byte? discountType)
        {
            switch (discountType)
            {
                case 1:
                    return "Giảm theo %";
                case 2:
                    return "Giảm theo số tiền";
                default:
                    return "Không xác định";
            }
        }
        
        // [windsurf]: Hàm định dạng giá trị giảm giá
        private string FormatDiscountValue(byte? discountType, decimal discountValue)
        {
            switch (discountType)
            {
                case 1:
                    return discountValue.ToString("N2") + "%";
                case 2:
                    return discountValue.ToString("N0") + " VNĐ";
                default:
                    return discountValue.ToString();
            }
        }
        
        // [windsurf]: Hàm lấy tên trạng thái
        private string GetStatusName(byte? status)
        {
            switch (status)
            {
                case 1:
                    return "Hoạt động";
                case 2:
                    return "Đã hết hạn";
                case 3:
                    return "Đã hủy";
                default:
                    return "Không xác định";
            }
        }
        
        // [windsurf]: Hàm lấy class badge cho trạng thái
        private string GetStatusBadgeClass(byte? status)
        {
            switch (status)
            {
                case 1:
                    return "bg-label-success";
                case 2:
                    return "bg-label-warning";
                case 3:
                    return "bg-label-danger";
                default:
                    return "bg-label-secondary";
            }
        }
        
        #endregion
    }
}