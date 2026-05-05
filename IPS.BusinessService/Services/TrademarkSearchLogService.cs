using IPS.DAL.Repositories;
using IPS.DomainEntities.SHTT;
using IPS.DomainEntities.Common;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace IPS.BusinessService.Services
{
    public class TrademarkSearchLogService 
    {
        private readonly TrademarkSearchLogRepository _trademarkSearchLogRepository;

        /// <summary>
        /// Khởi tạo service với repository
        /// </summary>
        /// <param name="trademarkSearchLogRepository">Repository xử lý dữ liệu log tìm kiếm nhãn hiệu</param>
        public TrademarkSearchLogService(TrademarkSearchLogRepository trademarkSearchLogRepository)
        {
            _trademarkSearchLogRepository = trademarkSearchLogRepository;
        }

        /// <summary>
        /// Lấy danh sách log tìm kiếm nhãn hiệu có phân trang và tìm kiếm
        /// </summary>
        /// <param name="pageNumber">Số trang</param>
        /// <param name="pageSize">Số bản ghi trên mỗi trang</param>
        /// <param name="id">ID log để tìm kiếm (tùy chọn)</param>
        /// <param name="searchQuery">Truy vấn tìm kiếm (tùy chọn)</param>
        /// <param name="ip">Địa chỉ IP để tìm kiếm (tùy chọn)</param>
        /// <param name="fromDate">Thời gian tạo từ (tùy chọn)</param>
        /// <param name="toDate">Thời gian tạo đến (tùy chọn)</param>
        /// <returns>Danh sách log tìm kiếm nhãn hiệu có phân trang và lọc theo các tiêu chí</returns>
        public async Task<PagedResult<TrademarkSearchLog>> GetPagedTrademarkSearchLogsAsync(int pageNumber, int pageSize, long? id, string searchQuery, string ip, DateTime? fromDate, DateTime? toDate)
        {
            return await _trademarkSearchLogRepository.GetPagedTrademarkSearchLogsAsync(pageNumber, pageSize, id, searchQuery, ip, fromDate, toDate);
        }

        /// <summary>
        /// Lấy thông tin log tìm kiếm nhãn hiệu theo ID
        /// </summary>
        /// <param name="id">ID của log tìm kiếm nhãn hiệu</param>
        /// <returns>Thông tin log tìm kiếm nhãn hiệu</returns>
        public async Task<TrademarkSearchLog?> GetTrademarkSearchLogByIdAsync(long id)
        {
            return await _trademarkSearchLogRepository.GetTrademarkSearchLogByIdAsync(id);
        }
    }
}
