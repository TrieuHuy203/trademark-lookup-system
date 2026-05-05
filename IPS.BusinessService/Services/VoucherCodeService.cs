using IPS.DAL.Repositories;
using IPS.DomainEntities.SHTT;
using IPS.DomainEntities.Common;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using IPS.BusinessService.Interfaces;

namespace IPS.BusinessService.Services
{
    /// <summary>
    /// Lớp triển khai các phương thức xử lý nghiệp vụ liên quan đến Voucher Code
    /// </summary>
    public class VoucherCodeService 
    {
        private readonly VoucherCodeRepository _voucherCodeRepository;
        private readonly IAdminActivityLogService? _activityLogService;

        /// <summary>
        /// Khởi tạo service với repository
        /// </summary>
        /// <param name="voucherCodeRepository">Repository xử lý dữ liệu voucher code</param>
        /// <param name="activityLogService">Service ghi log (optional)</param>
        public VoucherCodeService(VoucherCodeRepository voucherCodeRepository, IAdminActivityLogService? activityLogService = null)
        {
            _voucherCodeRepository = voucherCodeRepository;
            _activityLogService = activityLogService; // Optional
        }

        /// <summary>
        /// Lấy tất cả mã voucher
        /// </summary>
        /// <returns>Danh sách mã voucher</returns>
        public async Task<IEnumerable<VoucherCode>> GetAllVoucherCodesAsync()
        {
            return await _voucherCodeRepository.GetAllVoucherCodesAsync();
        }

        /// <summary>
        /// Lấy thông tin mã voucher theo ID
        /// </summary>
        /// <param name="id">ID của mã voucher</param>
        /// <returns>Thông tin mã voucher</returns>
        public async Task<VoucherCode?> GetVoucherCodeByIdAsync(int id)
        {
            return await _voucherCodeRepository.GetVoucherCodeByIdAsync(id);
        }

        /// <summary>
        /// Lấy thông tin mã voucher theo code
        /// </summary>
        /// <param name="code">Mã code của voucher</param>
        /// <returns>Thông tin mã voucher</returns>
        public async Task<VoucherCode?> GetVoucherCodeByCodeAsync(string code)
        {
            return await _voucherCodeRepository.GetVoucherCodeByCodeAsync(code);
        }

        /// <summary>
        /// Lấy danh sách mã voucher có phân trang và lọc theo các tiêu chí
        /// </summary>
        /// <param name="pageIndex">Chỉ số trang hiện tại</param>
        /// <param name="pageSize">Số lượng bản ghi trên một trang</param>
        /// <param name="id">ID của mã voucher cần tìm</param>
        /// <param name="code">Mã code của voucher cần tìm</param>
        /// <param name="discountType">Loại giảm giá cần tìm</param>
        /// <param name="status">Trạng thái mã voucher cần tìm</param>
        /// <param name="startDateFrom">Ngày bắt đầu từ</param>
        /// <param name="startDateTo">Ngày bắt đầu đến</param>
        /// <param name="endDateFrom">Ngày kết thúc từ</param>
        /// <param name="endDateTo">Ngày kết thúc đến</param>
        /// <returns>Kết quả phân trang chứa danh sách mã voucher</returns>
        public async Task<PagedResult<VoucherCode>> GetPagedVoucherCodesAsync(
            int pageIndex,
            int pageSize,
            int? id = null,
            string? code = null,
            byte? discountType = null,
            byte? status = null,
            DateTime? startDateFrom = null,
            DateTime? startDateTo = null,
            DateTime? endDateFrom = null,
            DateTime? endDateTo = null)
        {
            return await _voucherCodeRepository.GetPagedVoucherCodesAsync(
                pageIndex,
                pageSize,
                id,
                code,
                discountType,
                status,
                startDateFrom,
                startDateTo,
                endDateFrom,
                endDateTo);
        }
 

 ///[T.T] thêm mã voucher

            /// <summary>
            /// Tạo mới mã voucher với validation cơ bản
            /// </summary>
            public async Task<VoucherCode> CreateAsync(VoucherCode voucher)
            {
                if (voucher == null) throw new ArgumentNullException(nameof(voucher));
                if (string.IsNullOrWhiteSpace(voucher.Code)) throw new ArgumentException("Code is required");
                var exists = await _voucherCodeRepository.GetVoucherCodeByCodeAsync(voucher.Code);
                if (exists != null) throw new InvalidOperationException("Code already exists");
                if (voucher.StartDate > voucher.EndDate) throw new InvalidOperationException("StartDate must be before EndDate");
                voucher.TimeCreated = DateTime.Now;
                voucher.UsedQuantity = 0;
                var result = await _voucherCodeRepository.InsertAsync(voucher);
                
                // Ghi log (không ảnh hưởng kết quả nếu fail)
                try
                {
                    if (_activityLogService != null)
                    {
                        await _activityLogService.LogAsync(
                            adminUserId: null,
                            action: "Create",
                            oldValue: (VoucherCode?)null,
                            newValue: result,
                            description: $"Tạo voucher mới: {result.Code}"
                        );
                    }
                }
                catch
                {
                    // Ignore logging errors
                }
                
                return result;
            }


///[T.T] cập nhật mã voucher
        /// <summary>
        /// Cập nhật mã voucher
        /// </summary>
        public async Task UpdateAsync(VoucherCode voucher)
        {
            if (voucher == null) throw new ArgumentNullException(nameof(voucher));
            var existing = await _voucherCodeRepository.GetVoucherCodeByIdAsync(voucher.Id);
            if (existing == null) throw new InvalidOperationException("Voucher not found");
            if (!string.Equals(existing.Code, voucher.Code, StringComparison.OrdinalIgnoreCase))
            {
                var byCode = await _voucherCodeRepository.GetVoucherCodeByCodeAsync(voucher.Code);
                if (byCode != null && byCode.Id != voucher.Id) throw new InvalidOperationException("Code already in use");
            }
            if (voucher.StartDate > voucher.EndDate) throw new InvalidOperationException("StartDate must be before EndDate");
            if (voucher.TotalQuantity < existing.UsedQuantity) throw new InvalidOperationException("TotalQuantity cannot be less than UsedQuantity");

            // Lưu giá trị cũ để log
            var oldVoucher = new VoucherCode
            {
                Id = existing.Id,
                Code = existing.Code,
                DiscountType = existing.DiscountType,
                DiscountValue = existing.DiscountValue,
                Status = existing.Status
            };

            existing.Code = voucher.Code;
            existing.DiscountType = voucher.DiscountType;
            existing.DiscountValue = voucher.DiscountValue;
            existing.StartDate = voucher.StartDate;
            existing.EndDate = voucher.EndDate;
            existing.TotalQuantity = voucher.TotalQuantity;
            existing.Status = voucher.Status;
            existing.PackageTypeJsonArray = voucher.PackageTypeJsonArray;

            await _voucherCodeRepository.UpdateAsync(existing);
            
            // Ghi log (không ảnh hưởng kết quả nếu fail)
            try
            {
                if (_activityLogService != null)
                {
                    await _activityLogService.LogAsync(
                        adminUserId: null,
                        action: "Update",
                        oldValue: oldVoucher,
                        newValue: existing,
                        description: $"Cập nhật voucher: {existing.Code}"
                    );
                }
            }
            catch
            {
                // Ignore logging errors
            }
        }

        // (duplicate methods removed)  

        /// <summary>
        /// Bật trạng thái voucher (Active)
        /// </summary>
        public async Task EnableAsync(int id)
        {
            var v = await _voucherCodeRepository.GetVoucherCodeByIdAsync(id);
            if (v == null) throw new InvalidOperationException("Voucher not found");

            // If the voucher is expired, extend it by 30 days before enabling.
            if (v.EndDate < DateTime.Now)
            {
                v.EndDate = DateTime.Now.AddDays(30);
            }

            // Set to Active (1) and persist the changes
            v.Status = 1;
            await _voucherCodeRepository.UpdateAsync(v);
        }

        /// <summary>
        /// Vô hiệu hóa voucher (Inactive)
        /// </summary>
        public async Task DisableAsync(int id)
        {
            var v = await _voucherCodeRepository.GetVoucherCodeByIdAsync(id);
            if (v == null) throw new InvalidOperationException("Voucher not found");
            // 0 = Inactive
            await _voucherCodeRepository.SetStatusAsync(id, 0);
        }

            /// <summary>
            /// Xóa mã voucher
            /// </summary>
            public async Task DeleteAsync(int id)
            {
                // Lấy voucher trước khi xóa để log
                var voucher = await _voucherCodeRepository.GetVoucherCodeByIdAsync(id);
                
                await _voucherCodeRepository.DeleteAsync(id);
                
                // Ghi log (không ảnh hưởng kết quả nếu fail)
                try
                {
                    if (_activityLogService != null && voucher != null)
                    {
                        await _activityLogService.LogAsync(
                            adminUserId: null,
                            action: "Delete",
                            oldValue: voucher,
                            newValue: (VoucherCode?)null,
                            description: $"Xóa voucher: {voucher.Code}"
                        );
                    }
                }
                catch
                {
                    // Ignore logging errors
                }
            }
    }
}
