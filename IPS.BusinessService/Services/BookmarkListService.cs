using IPS.DAL.Repositories;
using IPS.DomainEntities.SHTT;
using IPS.DomainEntities.Common;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace IPS.BusinessService.Services
{
    public class BookmarkListService 
    {
        private readonly BookmarkListRepository _bookmarkListRepository;

        /// <summary>
        /// Khởi tạo service với repository
        /// </summary>
        /// <param name="bookmarkListRepository">Repository xử lý dữ liệu danh sách bookmark</param>
        public BookmarkListService(BookmarkListRepository bookmarkListRepository)
        {
            _bookmarkListRepository = bookmarkListRepository;
        }

        /// <summary>
        /// Lấy danh sách bookmark có phân trang và tìm kiếm
        /// </summary>
        /// <param name="pageNumber">Số trang</param>
        /// <param name="pageSize">Số bản ghi trên mỗi trang</param>
        /// <param name="id">ID danh sách bookmark để tìm kiếm (tùy chọn)</param>
        /// <param name="name">Tên danh sách bookmark để tìm kiếm (tùy chọn)</param>
        /// <param name="userId">ID người dùng để tìm kiếm (tùy chọn)</param>
        /// <param name="status">Trạng thái danh sách (tùy chọn)</param>
        /// <param name="type">Loại danh sách (tùy chọn)</param>
        /// <param name="fromDate">Ngày tạo từ (tùy chọn)</param>
        /// <param name="toDate">Ngày tạo đến (tùy chọn)</param>
        /// <returns>Danh sách bookmark có phân trang và lọc theo các tiêu chí</returns>
        public async Task<PagedResult<BookmarkList>> GetPagedBookmarkListsAsync(int pageNumber, int pageSize, int? id, string name, int? userId, byte? status, byte? type, DateTime? fromDate, DateTime? toDate)
        {
            return await _bookmarkListRepository.GetPagedBookmarkListsAsync(pageNumber, pageSize, id, name, userId, status, type, fromDate, toDate);
        }

        /// <summary>
        /// Lấy thông tin danh sách bookmark theo ID
        /// </summary>
        /// <param name="id">ID của danh sách bookmark</param>
        /// <returns>Thông tin danh sách bookmark</returns>
        public async Task<BookmarkList> GetBookmarkListByIdAsync(int id)
        {
            return await _bookmarkListRepository.GetBookmarkListByIdAsync(id);
        }

        /// <summary>
        /// Lấy danh sách bookmark theo người dùng
        /// </summary>
        /// <param name="userId">ID của người dùng</param>
        /// <returns>Danh sách bookmark của người dùng</returns>
        public async Task<IEnumerable<BookmarkList>> GetBookmarkListsByUserIdAsync(int userId)
        {
            return await _bookmarkListRepository.GetBookmarkListsByUserIdAsync(userId);
        }
    }
} 