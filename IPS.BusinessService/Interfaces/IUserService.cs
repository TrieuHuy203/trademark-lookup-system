using IPS.DomainEntities.SHTT;
using IPS.DomainEntities.Common;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace IPS.BusinessService.Interfaces
{
    public interface IUserService
    {
        Task<PagedResult<UserIpss>> GetPagedUsersAsync(int pageNumber, int pageSize, int? userId, string? email, string? lastName, string? firstName, bool? isVerifiedEmail, DateTime? fromDate, DateTime? toDate, int? roleId = null, DateTime? lastLoginFrom = null, DateTime? lastLoginTo = null, decimal? balanceMin = null, decimal? balanceMax = null, string? q = null, CancellationToken cancellationToken = default);

        Task<UserIpss?> GetUserByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<UserIpss?> GetUserByEmailAsync(string email, CancellationToken cancellationToken = default);

        Task<(bool Success, string? ErrorMessage)> CreateUserAsync(
            string email,
            string hashedPassword,
            string firstName,
            string lastName,
            short? deviceLimit,
            int? limitBookmarkList = null,
            int? limitNhanHieusInBookmarkList = null,
            int? limitNhanHieuTienTrinhNotification = null,
            decimal? balance = null,
            bool isVerifiedEmail = false,
            string? logoCompanyPhoto = null,
            CancellationToken cancellationToken = default);

        Task<(bool Success, string? ErrorMessage)> UpdateUserAsync(UserIpss user, CancellationToken cancellationToken = default);

        Task<(bool Success, string? ErrorMessage)> DeleteUserAsync(int id, CancellationToken cancellationToken = default);
    }
}
