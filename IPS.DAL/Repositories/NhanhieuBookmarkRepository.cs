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
    // // [windsurf]: Repository xử lý truy vấn dữ liệu NhanhieuBookmark
    public class NhanhieuBookmarkRepository
    {
        private readonly ShttContext _context;

        // // [windsurf]: Khởi tạo repository với context
        // // [windsurf]: @param context: Database context
        public NhanhieuBookmarkRepository(ShttContext context)
        {
            _context = context;
        }

        // // [windsurf]: Lấy tất cả bookmark nhãn hiệu
        // // [windsurf]: @returns: Danh sách bookmark nhãn hiệu
        public async Task<IEnumerable<NhanhieuBookmark>> GetAllNhanhieuBookmarksAsync()
        {
            return await _context.NhanhieuBookmarks
                .Include(nb => nb.List)
                .ToListAsync();
        }

        // // [windsurf]: Lấy danh sách bookmark nhãn hiệu có phân trang và tìm kiếm
        // // [windsurf]: @param pageIndex: Số trang
        // // [windsurf]: @param pageSize: Số bản ghi trên mỗi trang
        // // [windsurf]: @param listId: ID của bookmark list để tìm kiếm (tùy chọn)
        // // [windsurf]: @param soDon: Số đơn nhãn hiệu để tìm kiếm (tùy chọn)
        // // [windsurf]: @param fromDate: Ngày tạo từ (tùy chọn)
        // // [windsurf]: @param toDate: Ngày tạo đến (tùy chọn)
        // // [windsurf]: @returns: Danh sách bookmark nhãn hiệu có phân trang và lọc theo các tiêu chí
        public async Task<PagedResult<NhanhieuBookmark>> GetPagedNhanhieuBookmarksAsync(int pageIndex, int pageSize, int? listId, string soDon, DateTime? fromDate, DateTime? toDate)
        {
            // Đảm bảo pageNumber bắt đầu từ 1
            pageIndex = pageIndex < 1 ? 1 : pageIndex;
            
            // Tạo truy vấn cơ bản
            var query = _context.NhanhieuBookmarks
                .Include(nb => nb.List)
                .ThenInclude(list => list.User)
                .AsQueryable();
            
            // Áp dụng các điều kiện tìm kiếm
            if (listId.HasValue)
            {
                query = query.Where(nb => nb.ListId == listId.Value);
            }
            
            if (!string.IsNullOrWhiteSpace(soDon))
            {
                query = query.Where(nb => nb.SoDon.Contains(soDon));
            }
            
            if (fromDate.HasValue)
            {
                query = query.Where(nb => nb.TimeCreated >= fromDate.Value);
            }
            
            if (toDate.HasValue)
            {
                // Thêm 1 ngày vào toDate để bao gồm cả ngày kết thúc
                var nextDay = toDate.Value.AddDays(1);
                query = query.Where(nb => nb.TimeCreated < nextDay);
            }
            
            // Đếm tổng số bản ghi sau khi lọc
            var totalItems = await query.CountAsync();
            
            // Lấy dữ liệu theo trang sau khi lọc
            var data = await query
                .OrderByDescending(nb => nb.TimeCreated)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<NhanhieuBookmark>(pageSize, pageIndex, data, totalItems);
        }

        // // [windsurf]: Lấy thông tin bookmark nhãn hiệu theo ListId và SoDon
        // // [windsurf]: @param listId: ID của bookmark list
        // // [windsurf]: @param soDon: Số đơn nhãn hiệu
        // // [windsurf]: @returns: Thông tin bookmark nhãn hiệu
        public async Task<NhanhieuBookmark?> GetNhanhieuBookmarkAsync(int listId, string soDon)
        {
            return await _context.NhanhieuBookmarks
                .Include(nb => nb.List)
                .ThenInclude(list => list.User)
                .FirstOrDefaultAsync(nb => nb.ListId == listId && nb.SoDon == soDon);
        }
    }
}
