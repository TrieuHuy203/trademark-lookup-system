using IPS.DomainEntities.Common;
using IPS.DomainEntities.SHTT;
using System;
using System.Threading.Tasks;
using IPS.DAL.Repositories;

namespace IPS.BusinessService.Services
{
    /// <summary>
    /// Service xử lý nghiệp vụ đăng ký gói dịch vụ của người dùng
    /// </summary>
    public class UserSubscriptionService 
    {
        private readonly UserSubscriptionRepository _userSubscriptionRepository;

        /// <summary>
        /// Khởi tạo service với repository
        /// </summary>
        /// <param name="userSubscriptionRepository">Repository cho bảng UserSubscription</param>
        public UserSubscriptionService(UserSubscriptionRepository userSubscriptionRepository)
        {
            _userSubscriptionRepository = userSubscriptionRepository ?? throw new ArgumentNullException(nameof(userSubscriptionRepository));
        }

        /// <summary>
        /// Lấy danh sách đăng ký gói dịch vụ có phân trang và lọc theo các tiêu chí
        /// </summary>
        /// <param name="pageIndex">Chỉ số trang hiện tại</param>
        /// <param name="pageSize">Số lượng bản ghi trên một trang</param>
        /// <param name="id">ID đăng ký cần tìm (tùy chọn)</param>
        /// <param name="userId">ID người dùng cần tìm (tùy chọn)</param>
        /// <param name="type">Loại gói dịch vụ cần tìm (tùy chọn)</param>
        /// <param name="packageId">ID gói dịch vụ cần tìm (tùy chọn)</param>
        /// <param name="status">Trạng thái đăng ký cần tìm (tùy chọn)</param>
        /// <param name="startDateFrom">Ngày bắt đầu từ (tùy chọn)</param>
        /// <param name="startDateTo">Ngày bắt đầu đến (tùy chọn)</param>
        /// <param name="endDateFrom">Ngày kết thúc từ (tùy chọn)</param>
        /// <param name="endDateTo">Ngày kết thúc đến (tùy chọn)</param>
        /// <returns>Danh sách đăng ký gói dịch vụ có phân trang</returns>
        public async Task<PagedResult<UserSubscription>> GetPagedUserSubscriptionsAsync(
            int pageIndex,
            int pageSize,
            long? id = null,
            int? userId = null,
            byte? type = null,
            int? packageId = null,
            byte? status = null,
            DateTime? startDateFrom = null,
            DateTime? startDateTo = null,
            DateTime? endDateFrom = null,
            DateTime? endDateTo = null)
        {
            // Gọi phương thức từ repository
            return await _userSubscriptionRepository.GetPagedUserSubscriptionsAsync(
                pageIndex,
                pageSize,
                id,
                userId,
                type,
                packageId,
                status,
                startDateFrom,
                startDateTo,
                endDateFrom,
                endDateTo);
        }

        /// <summary>
        /// Lấy thông tin chi tiết đăng ký gói dịch vụ theo ID
        /// </summary>
        /// <param name="id">ID đăng ký cần lấy thông tin</param>
        /// <returns>Thông tin chi tiết đăng ký gói dịch vụ</returns>
        public async Task<UserSubscription> GetUserSubscriptionByIdAsync(long id)
        {
            return await _userSubscriptionRepository.GetUserSubscriptionByIdAsync(id);
        }
    }
}
