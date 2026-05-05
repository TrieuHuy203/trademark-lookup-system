using IPS.DomainEntities;
using IPS.DomainEntities.Common;
using IPS.DomainEntities.SHTT;
using Microsoft.EntityFrameworkCore;

namespace IPS.DAL.Repositories
{
    /// <summary>
    /// Repository xu1eed lu00fd truy vu1ea5n du1eef liu1ec7u u0111u0103ng ku00fd gu00f3i du1ecbch vu1ee5 cu1ee7a ngu01b0u1eddi du00f9ng
    /// </summary>
    public class UserSubscriptionRepository 
    {
        private readonly ShttContext _context;

        /// <summary>
        /// Khu1edfi tu1ea1o repository vu1edbi DbContext
        /// </summary>
        /// <param name="context">DbContext cu1ee7a Entity Framework</param>
        public UserSubscriptionRepository(ShttContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

       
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
            // Lu1ea5y query ban u0111u1ea7u
            var query = _context.UserSubscriptions
                .Include(s => s.User).AsQueryable();

            // u00c1p du1ee5ng cu00e1c u0111iu1ec1u kiu1ec7n lu1ecdc
            if (id.HasValue)
            {
                query = query.Where(s => s.Id == id.Value);
            }

            if (userId.HasValue)
            {
                query = query.Where(s => s.UserId == userId.Value);
            }

            if (type.HasValue)
            {
                query = query.Where(s => s.Type == type.Value);
            }

            if (packageId.HasValue)
            {
                query = query.Where(s => s.PackageId == packageId.Value);
            }

            if (status.HasValue)
            {
                query = query.Where(s => s.Status == status.Value);
            }

            if (startDateFrom.HasValue)
            {
                query = query.Where(s => s.StartDate >= startDateFrom.Value);
            }

            if (startDateTo.HasValue)
            {
                // u0110u1ec3 u0111u1ea3m bu1ea3o bao gu1ed3m cu1ea3 ngu00e0y cuu1ed1i cu00f9ng, thu00eam 1 ngu00e0y vu00e0o startDateTo
                var endDate = startDateTo.Value.AddDays(1);
                query = query.Where(s => s.StartDate < endDate);
            }

            if (endDateFrom.HasValue)
            {
                query = query.Where(s => s.EndDate >= endDateFrom.Value);
            }

            if (endDateTo.HasValue)
            {
                // u0110u1ec3 u0111u1ea3m bu1ea3o bao gu1ed3m cu1ea3 ngu00e0y cuu1ed1i cu00f9ng, thu00eam 1 ngu00e0y vu00e0o endDateTo
                var endDate = endDateTo.Value.AddDays(1);
                query = query.Where(s => s.EndDate < endDate);
            }

            // Su1eafp xu1ebfp ku1ebft quu1ea3 theo ID giu1ea3m du1ea7n (mu1edbi nhu1ea5t lu00ean u0111u1ea7u)
            query = query.OrderByDescending(s => s.Id);

            // Thu1ef1c hiu1ec7n phu00e2n trang
            int totalRecords = await query.CountAsync();
            var items = await query.Skip((pageIndex - 1) * pageSize)
                                 .Take(pageSize)
                                 .ToListAsync();

            // Tru1ea3 vu1ec1 ku1ebft quu1ea3 cu00f3 phu00e2n trang
            return new PagedResult<UserSubscription>(pageSize, pageIndex, items, totalRecords);
        }

        /// <summary>
        /// Lu1ea5y thu00f4ng tin chi tiu1ebft u0111u0103ng ku00fd gu00f3i du1ecbch vu1ee5 theo ID
        /// </summary>
        /// <param name="id">ID u0111u0103ng ku00fd cu1ea7n lu1ea5y thu00f4ng tin</param>
        /// <returns>Thu00f4ng tin chi tiu1ebft u0111u0103ng ku00fd gu00f3i du1ecbch vu1ee5</returns>
        public async Task<UserSubscription> GetUserSubscriptionByIdAsync(long id)
        {
            return await _context.UserSubscriptions
                .Include(s => s.User)
                .Include(s => s.UserSubscriptionDetails)
                .FirstOrDefaultAsync(s => s.Id == id) ?? null;
        }
    }
}
