using System;
using IPS.DomainEntities;
using IPS.DomainEntities.SHTT;
using IPS.DomainEntities.Common;
using Microsoft.EntityFrameworkCore;

namespace IPS.DAL.Repositories
{
    /// <summary>
    /// Lớp triển khai các phương thức thao tác với dữ liệu mã voucher
    /// </summary>
    public class VoucherCodeRepository 
    {
        private readonly ShttContext _context;

        /// <summary>
        /// Khởi tạo repository với context
        /// </summary>
        /// <param name="context">Database context</param>
        public VoucherCodeRepository(ShttContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Lấy tất cả mã voucher
        /// </summary>
        /// <returns>Danh sách mã voucher</returns>
        public async Task<IEnumerable<VoucherCode>> GetAllVoucherCodesAsync()
        {
            return await _context.VoucherCodes.ToListAsync();
        }

        /// <summary>
        /// Lấy thông tin mã voucher theo ID
        /// </summary>
        /// <param name="id">ID của mã voucher</param>
        /// <returns>Thông tin mã voucher</returns>
        public async Task<VoucherCode?> GetVoucherCodeByIdAsync(int id)
        {
            return await _context.VoucherCodes.FindAsync(id);
        }

        /// <summary>
        /// Lấy thông tin mã voucher theo code
        /// </summary>
        /// <param name="code">Mã code của voucher</param>
        /// <returns>Thông tin mã voucher</returns>
        public async Task<VoucherCode?> GetVoucherCodeByCodeAsync(string code)
        {
            return await _context.VoucherCodes
                .FirstOrDefaultAsync(v => v.Code == code);
        }

        /// <summary>
        /// Windsurf: Lấy danh sách mã voucher có phân trang và lọc theo các tiêu chí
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
            // Windsurf: Tạo truy vấn cơ bản
            var query = _context.VoucherCodes.AsQueryable();

            // Windsurf: Áp dụng các điều kiện lọc nếu có
            if (id.HasValue)
            {
                query = query.Where(v => v.Id == id.Value);
            }

            if (!string.IsNullOrEmpty(code))
            {
                query = query.Where(v => v.Code.Contains(code));
            }

            if (discountType.HasValue)
            {
                query = query.Where(v => v.DiscountType == discountType.Value);
            }

            if (status.HasValue)
            {
                query = query.Where(v => v.Status == status.Value);
            }

            if (startDateFrom.HasValue)
            {
                query = query.Where(v => v.StartDate >= startDateFrom.Value);
            }

            if (startDateTo.HasValue)
            {
                query = query.Where(v => v.StartDate <= startDateTo.Value);
            }

            if (endDateFrom.HasValue)
            {
                query = query.Where(v => v.EndDate >= endDateFrom.Value);
            }

            if (endDateTo.HasValue)
            {
                query = query.Where(v => v.EndDate <= endDateTo.Value);
            }

            // Windsurf: Đếm tổng số bản ghi thỏa mãn điều kiện
            var totalItems = await query.CountAsync();

            // Windsurf: Sắp xếp và phân trang kết quả
            var items = await query
                .OrderByDescending(v => v.Id)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Windsurf: Trả về kết quả phân trang
            return new PagedResult<VoucherCode>(pageSize, pageIndex, items, totalItems);
        }
///[T.T] thêm mã voucher
        /// <summary>
        /// Thêm mã voucher mới vào CSDL
        /// </summary>
        public async Task<VoucherCode> InsertAsync(VoucherCode entity)
        {
            _context.VoucherCodes.Add(entity);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException dbEx)
            {
                // surface DB errors clearly
                throw new InvalidOperationException("Database error when inserting voucher: " + dbEx.Message, dbEx);
            }
            return entity;
        }


/// [T.T] cập nhật mã voucher
        /// <summary>
        /// Cập nhật mã voucher
        /// </summary>
        public async Task UpdateAsync(VoucherCode entity)
        {
            _context.VoucherCodes.Update(entity);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Cập nhật trạng thái mã voucher (không thay đổi các trường khác)
        /// </summary>
        public async Task SetStatusAsync(int id, byte status)
        {
            var entity = await _context.VoucherCodes.FindAsync(id);
            if (entity == null) throw new InvalidOperationException("Voucher not found");
            entity.Status = status;
            _context.VoucherCodes.Update(entity);
            await _context.SaveChangesAsync();
        }


/// [T.T] xóa mã voucher
/// <summary>
/// Xóa (hoặc soft-delete) mã voucher theo id
/// </summary>
public async Task DeleteAsync(int id)
        {
            var entity = await _context.VoucherCodes.FindAsync(id);
            if (entity == null) return;

            // Soft-delete: mark entity as deleted and set deletion time
            entity.IsDeleted = true;
            entity.TimeDeleted = DateTime.UtcNow;
            _context.VoucherCodes.Update(entity);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException dbEx)
            {
                throw new InvalidOperationException("Database error when deleting voucher: " + dbEx.Message, dbEx);
            }
        }
    }
}
