using IPS.DomainEntities.SHTT;
using IPS.DomainEntities;
using Microsoft.EntityFrameworkCore;

namespace IPS.DAL.Repositories
{
    /// <summary>
    /// Repository xử lý truy vấn dữ liệu giao dịch người dùng
    /// </summary>
    public class UserTransactionRepository 
    {
        private readonly ShttContext _context;

        /// <summary>
        /// Khởi tạo repository với DbContext
        /// </summary>
        /// <param name="context">DbContext của ứng dụng</param>
        public UserTransactionRepository(ShttContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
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
        public async Task<(IEnumerable<UserTransaction> Items, int TotalCount)> GetPagedUserTransactionsAsync(
            int pageIndex, 
            int pageSize, 
            long? id = null, 
            int? userId = null, 
            byte? type = null, 
            DateTime? dateFrom = null, 
            DateTime? dateTo = null)
        {
            // Tạo query cơ bản
            var query = _context.UserTransactions.AsQueryable();

            // Áp dụng các điều kiện lọc nếu có
            if (id.HasValue)
            {
                query = query.Where(ut => ut.Id == id.Value);
            }

            if (userId.HasValue)
            {
                query = query.Where(ut => ut.UserId == userId.Value);
            }

            if (type.HasValue)
            {
                query = query.Where(ut => ut.Type == type.Value);
            }

            if (dateFrom.HasValue)
            {
                query = query.Where(ut => ut.TimeCreated >= dateFrom.Value);
            }

            if (dateTo.HasValue)
            {
                // Thêm 1 ngày vào dateTo để bao gồm cả ngày kết thúc
                var nextDay = dateTo.Value.AddDays(1);
                query = query.Where(ut => ut.TimeCreated < nextDay);
            }

            // Đếm tổng số bản ghi thỏa mãn điều kiện
            var totalCount = await query.CountAsync();

            // Áp dụng phân trang và sắp xếp (mới nhất đầu tiên)
            var items = await query
                .OrderByDescending(ut => ut.TimeCreated)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        /// <summary>
        /// Lấy thông tin chi tiết giao dịch người dùng theo ID
        /// </summary>
        /// <param name="id">ID giao dịch cần lấy thông tin</param>
        /// <returns>Thông tin chi tiết giao dịch người dùng</returns>
        public async Task<UserTransaction> GetUserTransactionByIdAsync(long id)
        {
            return await _context.UserTransactions
                .FirstOrDefaultAsync(ut => ut.Id == id);
        }
    }
} 