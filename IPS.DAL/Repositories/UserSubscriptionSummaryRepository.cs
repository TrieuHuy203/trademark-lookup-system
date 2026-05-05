using IPS.DomainEntities;
using IPS.DomainEntities.Common;
using IPS.DomainEntities.SHTT;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace IPS.DAL.Repositories
{
    /// <summary>
    /// Cline: Repository cho UserSubscriptionSummary
    /// </summary>
    public class UserSubscriptionSummaryRepository
    {
        private readonly ShttContext _context;

        /// <summary>
        /// Cline: Khởi tạo repository với context
        /// </summary>
        /// <param name="context">Cline: DB Context</param>
        public UserSubscriptionSummaryRepository(ShttContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <summary>
        /// Cline: Lấy danh sách User Subscription Summary có phân trang
        /// </summary>
        /// <param name="pageIndex">Cline: Trang hiện tại</param>
        /// <param name="pageSize">Cline: Số lượng bản ghi trên mỗi trang</param>
        /// <param name="userId">Cline: User ID</param>
        /// <param name="packageId">Cline: Package ID</param>
        /// <param name="dateFrom">Cline: Ngày bắt đầu từ ngày</param>
        /// <param name="dateTo">Cline: Ngày kết thúc đến ngày</param>
        /// <returns>Cline: Danh sách User Subscription Summary có phân trang</returns>
        public async Task<PagedResult<UserSubscriptionSummary>> GetPagedUserSubscriptionSummariesAsync(
            int pageIndex,
            int pageSize,
            int? userId = null,
            int? packageId = null,
            DateTime? dateFrom = null,
            DateTime? dateTo = null)
        {
            var query = _context.UserSubscriptionSummaries.AsQueryable();

            if (userId.HasValue)
            {
                query = query.Where(x => x.UserId == userId.Value);
            }

            if (packageId.HasValue)
            {
                query = query.Where(x => x.PackageId == packageId.Value);
            }

            if (dateFrom.HasValue)
            {
                query = query.Where(x => x.EndDate >= dateFrom.Value || x.TimeCreated >= dateFrom.Value || x.TimeUpdated >= dateFrom.Value);
            }

            if (dateTo.HasValue)
            {
                query = query.Where(x => x.EndDate <= dateTo.Value || x.TimeCreated <= dateTo.Value || x.TimeUpdated <= dateTo.Value);
            }

            var totalItems = await query.CountAsync();
            var items = await query
                .OrderByDescending(x => x.TimeCreated)
                .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

            return new PagedResult<UserSubscriptionSummary>(pageSize, pageIndex, items, totalItems);

        }

        /// <summary>
        /// Cline: Lấy thông tin chi tiết User Subscription Summary theo ID
        /// </summary>
        /// <param name="userId">Cline: User ID</param>
        /// <param name="packageId">Cline: Package ID</param>
        /// <returns>Cline: Thông tin chi tiết User Subscription Summary</returns>
        public async Task<UserSubscriptionSummary> GetUserSubscriptionSummaryByIdAsync(int userId, int packageId)
        {
            return await _context.UserSubscriptionSummaries
                .FirstOrDefaultAsync(x => x.UserId == userId && x.PackageId == packageId);
        }
    }
}
