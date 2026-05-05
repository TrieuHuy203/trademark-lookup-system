using IPS.DomainEntities.Common;
using IPS.DomainEntities.SHTT;
using System;
using System.Threading.Tasks;
using IPS.DAL.Repositories;

namespace IPS.BusinessService.Services
{
    /// <summary>
    /// Cline: Service xử lý nghiệp vụ User Subscription Summary
    /// </summary>
    public class UserSubscriptionSummaryService
    {
        private readonly UserSubscriptionSummaryRepository _userSubscriptionSummaryRepository;

        /// <summary>
        /// Cline: Khởi tạo service với repository
        /// </summary>
        /// <param name="userSubscriptionSummaryRepository">Cline: Repository truy cập dữ liệu User Subscription Summary</param>
        public UserSubscriptionSummaryService(UserSubscriptionSummaryRepository userSubscriptionSummaryRepository)
        {
            _userSubscriptionSummaryRepository = userSubscriptionSummaryRepository ??
                                                 throw new ArgumentNullException(
                                                     nameof(userSubscriptionSummaryRepository));
        }

                /// <returns>Cline: Danh sách User Subscription Summary có phân trang</returns>
        public async Task<PagedResult<UserSubscriptionSummary>> GetPagedUserSubscriptionSummariesAsync(
            int pageIndex,
            int pageSize,
            int? userId = null,
            int? packageId = null,
            DateTime? dateFrom = null,
            DateTime? dateTo = null)
        {
            return await _userSubscriptionSummaryRepository.GetPagedUserSubscriptionSummariesAsync(
                pageIndex,
                pageSize,
                userId,
                packageId,
                dateFrom,
                dateTo);
        }

        ///<summary>
        /// Cline: Lấy thông tin chi tiết User Subscription Summary theo ID
        /// </summary>
        /// <param name="userId">Cline: User ID</param>
        /// <param name="packageId">Cline: Package ID</param>
        /// <returns>Cline: Thông tin chi tiết User Subscription Summary</returns>
        public async Task<UserSubscriptionSummary> GetUserSubscriptionSummaryByIdAsync(int userId, int packageId)
        {
            return await _userSubscriptionSummaryRepository.GetUserSubscriptionSummaryByIdAsync(userId, packageId);
        }
    }
}