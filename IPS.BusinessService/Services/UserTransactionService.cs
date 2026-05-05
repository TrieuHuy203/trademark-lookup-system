using IPS.DomainEntities.SHTT;
using IPS.DomainEntities.Common;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using IPS.DAL.Repositories;

namespace IPS.BusinessService.Services
{
    /// <summary>
    /// Service xử lý nghiệp vụ giao dịch người dùng
    /// </summary>
    public class UserTransactionService 
    {
        private readonly UserTransactionRepository _userTransactionRepository;

        /// <summary>
        /// Khởi tạo service với repository
        /// </summary>
        /// <param name="userTransactionRepository">Repository xử lý truy vấn dữ liệu giao dịch người dùng</param>
        public UserTransactionService(UserTransactionRepository userTransactionRepository)
        {
            _userTransactionRepository = userTransactionRepository ?? throw new ArgumentNullException(nameof(userTransactionRepository));
        }

        /// <summary>
        /// Lấy danh sách giao dịch người dùng có phân trang và lọc theo các tiêu chí
        /// </summary>
        /// <param name="pageIndex">Chỉ số trang hiện tại</param>
        /// <param name="pageSize">Số lượng bản ghi trên một trang</param>
        /// <param name="id">ID giao dịch cần tìm (tùy chọn)</param>
        /// <param name="userId">ID người dùng cần tìm (tùy chọn)</param>
        /// <param name="type">Loại giao dịch cần tìm (tùy chọn)</param>
        /// <param name="dateFrom">Thời gian bắt đầu (tùy chọn)</param>
        /// <param name="dateTo">Thời gian kết thúc (tùy chọn)</param>
        /// <returns>Danh sách giao dịch người dùng có phân trang</returns>
        public async Task<PagedResult<UserTransaction>> GetPagedUserTransactionsAsync(
            int pageIndex, 
            int pageSize, 
            long? id = null, 
            int? userId = null, 
            byte? type = null, 
            DateTime? dateFrom = null, 
            DateTime? dateTo = null)
        {
            // Đảm bảo pageIndex và pageSize hợp lệ
            if (pageIndex < 1)
            {
                pageIndex = 1;
            }
            
            if (pageSize < 1)
            {
                pageSize = 10; // Mặc định pageSize là 10
            }

            // Gọi repository để lấy dữ liệu
            var (items, totalCount) = await _userTransactionRepository.GetPagedUserTransactionsAsync(
                pageIndex, 
                pageSize, 
                id, 
                userId, 
                type, 
                dateFrom, 
                dateTo);

            // Tạo đối tượng PagedResult<UserTransaction> và trả về
            return new PagedResult<UserTransaction>(pageSize, pageIndex, items, totalCount);
        }

        /// <summary>
        /// Lấy thông tin chi tiết giao dịch người dùng theo ID
        /// </summary>
        /// <param name="id">ID giao dịch cần lấy thông tin</param>
        /// <returns>Thông tin chi tiết giao dịch người dùng</returns>
        public async Task<UserTransaction> GetUserTransactionByIdAsync(long id)
        {
            return await _userTransactionRepository.GetUserTransactionByIdAsync(id);
        }
    }
} 