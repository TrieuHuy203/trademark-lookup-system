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
    public class BookmarkListRepository
    {
        private readonly ShttContext _context;

        /// <summary>
        /// Khởi tạo repository với context
        /// </summary>
        /// <param name="context">Database context</param>
        public BookmarkListRepository(ShttContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Lấy tất cả danh sách bookmark
        /// </summary>
        /// <returns>Danh sách bookmark</returns>
        public async Task<IEnumerable<BookmarkList>> GetAllBookmarkListsAsync()
        {
            return await _context.BookmarkLists.ToListAsync();
        }

        /// <summary>
        /// Lấy danh sách bookmark có phân trang và tìm kiếm
        /// </summary>
        /// <param name="pageIndex">Số trang</param>
        /// <param name="pageSize">Số bản ghi trên mỗi trang</param>
        /// <param name="id">ID danh sách bookmark để tìm kiếm (tùy chọn)</param>
        /// <param name="name">Tên danh sách bookmark để tìm kiếm (tùy chọn)</param>
        /// <param name="userId">ID người dùng để tìm kiếm (tùy chọn)</param>
        /// <param name="status">Trạng thái danh sách (tùy chọn)</param>
        /// <param name="type">Loại danh sách (tùy chọn)</param>
        /// <param name="fromDate">Ngày tạo từ (tùy chọn)</param>
        /// <param name="toDate">Ngày tạo đến (tùy chọn)</param>
        /// <returns>Danh sách bookmark có phân trang và lọc theo các tiêu chí</returns>
        public async Task<PagedResult<BookmarkList>> GetPagedBookmarkListsAsync(int pageIndex, int pageSize, int? id, string name, int? userId, byte? status, byte? type, DateTime? fromDate, DateTime? toDate)
        {
            // Đảm bảo pageNumber bắt đầu từ 1
            pageIndex = pageIndex < 1 ? 1 : pageIndex;
            
            // Tạo truy vấn cơ bản
            var query = _context.BookmarkLists
                .Include(b => b.User)
                .AsQueryable();
            
            // Áp dụng các điều kiện tìm kiếm
            if (id.HasValue)
            {
                query = query.Where(b => b.Id == id.Value);
            }
            
            if (!string.IsNullOrWhiteSpace(name))
            {
                query = query.Where(b => b.Name.Contains(name));
            }
            
            if (userId.HasValue)
            {
                query = query.Where(b => b.UserId == userId.Value);
            }
            
            if (status.HasValue)
            {
                query = query.Where(b => b.Status == status.Value);
            }
            
            if (type.HasValue)
            {
                query = query.Where(b => b.Type == type.Value);
            }
            
            if (fromDate.HasValue)
            {
                query = query.Where(b => b.TimeCreated >= fromDate.Value);
            }
            
            if (toDate.HasValue)
            {
                // Thêm 1 ngày vào toDate để bao gồm cả ngày kết thúc
                var nextDay = toDate.Value.AddDays(1);
                query = query.Where(b => b.TimeCreated < nextDay);
            }
            
            // Đếm tổng số bản ghi sau khi lọc
            var totalItems = await query.CountAsync();
            
            // Lấy dữ liệu theo trang sau khi lọc
            var data = await query
                .OrderByDescending(b => b.TimeCreated)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<BookmarkList>(pageSize, pageIndex, data, totalItems);
            
        }

        /// <summary>
        /// Lấy thông tin danh sách bookmark theo ID
        /// </summary>
        /// <param name="id">ID của danh sách bookmark</param>
        /// <returns>Thông tin danh sách bookmark</returns>
        public async Task<BookmarkList?> GetBookmarkListByIdAsync(int id)
        {
            return await _context.BookmarkLists
                .Include(b => b.User)
                .Include(b => b.NhanhieuBookmarks)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        /// <summary>
        /// Lấy danh sách bookmark theo người dùng
        /// </summary>
        /// <param name="userId">ID của người dùng</param>
        /// <returns>Danh sách bookmark của người dùng</returns>
        public async Task<IEnumerable<BookmarkList>> GetBookmarkListsByUserIdAsync(int userId)
        {
            return await _context.BookmarkLists
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.TimeCreated)
                .ToListAsync();
        }
    }
} 