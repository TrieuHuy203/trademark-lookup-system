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
    public class TrademarkSearchLogRepository
    {
        private readonly ShttContext _context;

        /// <summary>
        /// Khởi tạo repository với context
        /// </summary>
        /// <param name="context">Database context</param>
        public TrademarkSearchLogRepository(ShttContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Lấy tất cả log tìm kiếm nhãn hiệu
        /// </summary>
        /// <returns>Danh sách log tìm kiếm nhãn hiệu</returns>
        public async Task<IEnumerable<TrademarkSearchLog>> GetAllTrademarkSearchLogsAsync()
        {
            return await _context.TrademarkSearchLogs.ToListAsync();
        }

        /// <summary>
        /// Lấy danh sách log tìm kiếm nhãn hiệu có phân trang và tìm kiếm
        /// </summary>
        /// <param name="pageIndex">Số trang</param>
        /// <param name="pageSize">Số bản ghi trên mỗi trang</param>
        /// <param name="id">ID log để tìm kiếm (tùy chọn)</param>
        /// <param name="searchQuery">Truy vấn tìm kiếm (tùy chọn)</param>
        /// <param name="ip">Địa chỉ IP để tìm kiếm (tùy chọn)</param>
        /// <param name="fromDate">Thời gian tạo từ (tùy chọn)</param>
        /// <param name="toDate">Thời gian tạo đến (tùy chọn)</param>
        /// <returns>Danh sách log tìm kiếm nhãn hiệu có phân trang và lọc theo các tiêu chí</returns>
        public async Task<PagedResult<TrademarkSearchLog>> GetPagedTrademarkSearchLogsAsync(int pageIndex, int pageSize, long? id, string searchQuery, string ip, DateTime? fromDate, DateTime? toDate)
        {
            // windsurf: Đảm bảo pageNumber bắt đầu từ 1
            pageIndex = pageIndex < 1 ? 1 : pageIndex;
            
            // windsurf: Tạo truy vấn cơ bản
            var query = _context.TrademarkSearchLogs.AsQueryable();
            
            // windsurf: Áp dụng các điều kiện tìm kiếm
            if (id.HasValue)
            {
                query = query.Where(t => t.Id == id.Value);
            }
            
            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                query = query.Where(t => t.SearchQuery.Contains(searchQuery));
            }
            
            if (!string.IsNullOrWhiteSpace(ip))
            {
                query = query.Where(t => t.Ip.Contains(ip));
            }
            
            if (fromDate.HasValue)
            {
                query = query.Where(t => t.TimeCreated >= fromDate.Value);
            }
            
            if (toDate.HasValue)
            {
                // windsurf: Thêm 1 ngày vào toDate để bao gồm cả ngày kết thúc
                var nextDay = toDate.Value.AddDays(1);
                query = query.Where(t => t.TimeCreated < nextDay);
            }
            
            // windsurf: Đếm tổng số bản ghi sau khi lọc
            var totalItems = await query.CountAsync();
            
            // windsurf: Lấy dữ liệu theo trang sau khi lọc
            var data = await query
                .OrderByDescending(t => t.TimeCreated)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<TrademarkSearchLog>(pageSize, pageIndex, data, totalItems);
        }

        /// <summary>
        /// Lấy thông tin log tìm kiếm nhãn hiệu theo ID
        /// </summary>
        /// <param name="id">ID của log tìm kiếm nhãn hiệu</param>
        /// <returns>Thông tin log tìm kiếm nhãn hiệu</returns>
        public async Task<TrademarkSearchLog?> GetTrademarkSearchLogByIdAsync(long id)
        {
            return await _context.TrademarkSearchLogs.FindAsync(id);
        }
    }
}
