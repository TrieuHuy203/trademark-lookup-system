using IPS.DomainEntities;
using IPS.DomainEntities.SHTT;
using IPS.DomainEntities.Common;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IPS.DAL.Repositories
{
    public class NhanHieuUserNoteRepository
    {
        private readonly ShttContext _context;

        /// <summary>
        /// Khởi tạo repository với context
        /// </summary>
        /// <param name="context">Database context</param>
        public NhanHieuUserNoteRepository(ShttContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Lấy tất cả ghi chú của người dùng về nhãn hiệu
        /// </summary>
        /// <returns>Danh sách ghi chú của người dùng về nhãn hiệu</returns>
        public async Task<IEnumerable<NhanHieuUserNote>> GetAllNhanHieuUserNotesAsync()
        {
            return await _context.NhanHieuUserNotes.Include(n => n.User).ToListAsync();
        }

        /// <summary>
        /// Lấy danh sách ghi chú của người dùng về nhãn hiệu có phân trang và tìm kiếm
        /// </summary>
        /// <param name="pageIndex">Số trang</param>
        /// <param name="pageSize">Số bản ghi trên mỗi trang</param>
        /// <param name="userId">ID người dùng (tùy chọn)</param>
        /// <param name="nhanHieuSoDon">Số đơn nhãn hiệu (tùy chọn)</param>
        /// <param name="autoNumber">Số tự tăng (tùy chọn)</param>
        /// <param name="fromDate">Thời gian tạo từ (tùy chọn)</param>
        /// <param name="toDate">Thời gian tạo đến (tùy chọn)</param>
        /// <returns>Danh sách ghi chú của người dùng về nhãn hiệu có phân trang và lọc theo các tiêu chí</returns>
        public async Task<PagedResult<NhanHieuUserNote>> GetPagedNhanHieuUserNotesAsync(int pageIndex, int pageSize, int? userId, string nhanHieuSoDon, long? autoNumber, DateTime? fromDate, DateTime? toDate)
        {
            // cursor: Đảm bảo pageNumber bắt đầu từ 1
            pageIndex = pageIndex < 1 ? 1 : pageIndex;
            
            // cursor: Tạo truy vấn cơ bản
            var query = _context.NhanHieuUserNotes
                .Include(n => n.User)
                .AsQueryable();
            
            // cursor: Áp dụng các điều kiện tìm kiếm
            if (userId.HasValue)
            {
                query = query.Where(n => n.UserId == userId.Value);
            }
            
            if (!string.IsNullOrWhiteSpace(nhanHieuSoDon))
            {
                query = query.Where(n => n.NhanHieuSoDon.Contains(nhanHieuSoDon));
            }
            
            if (autoNumber.HasValue)
            {
                query = query.Where(n => n.AutoNumber == autoNumber.Value);
            }
            
            if (fromDate.HasValue)
            {
                query = query.Where(n => n.TimeCreated >= fromDate.Value);
            }
            
            if (toDate.HasValue)
            {
                // cursor: Thêm 1 ngày vào toDate để bao gồm cả ngày kết thúc
                var nextDay = toDate.Value.AddDays(1);
                query = query.Where(n => n.TimeCreated < nextDay);
            }
            
            // cursor: Đếm tổng số bản ghi sau khi lọc
            var totalItems = await query.CountAsync();
            
            // cursor: Lấy dữ liệu theo trang sau khi lọc
            var data = await query
                .OrderByDescending(n => n.TimeUpdated)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<NhanHieuUserNote>(pageSize, pageIndex, data, totalItems);
        }

        /// <summary>
        /// Lấy thông tin ghi chú của người dùng về nhãn hiệu theo ID
        /// </summary>
        /// <param name="userId">ID của người dùng</param>
        /// <param name="nhanHieuSoDon">Số đơn nhãn hiệu</param>
        /// <param name="autoNumber">Số tự tăng</param>
        /// <returns>Thông tin ghi chú của người dùng về nhãn hiệu</returns>
        public async Task<NhanHieuUserNote?> GetNhanHieuUserNoteByKeysAsync(int userId, string nhanHieuSoDon, long autoNumber)
        {
            return await _context.NhanHieuUserNotes
                .Include(n => n.User)
                .FirstOrDefaultAsync(n => 
                    n.UserId == userId && 
                    n.NhanHieuSoDon == nhanHieuSoDon && 
                    n.AutoNumber == autoNumber);
        }
    }
} 