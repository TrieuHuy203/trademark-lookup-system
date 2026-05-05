using System;
using IPS.BusinessService.Interfaces;
using IPS.DAL.Repositories;
using IPS.DomainEntities.SHTT;
using IPS.DomainEntities.Common;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
namespace IPS.BusinessService.Services
{
    public class UserRoleService : IUserRoleService
    {
        private readonly IUserRoleRepository _userRoleRepository;
        private readonly IAdminActivityLogService? _activityLogService;

        public UserRoleService(IUserRoleRepository userRoleRepository, IAdminActivityLogService? activityLogService = null)
        {
            _userRoleRepository = userRoleRepository;
            _activityLogService = activityLogService;
        }

        public async Task<IReadOnlyList<UserRole>> GetAllUserRolesAsync(CancellationToken cancellationToken = default)
        {
            var list = await _userRoleRepository.GetAllUserRolesAsync(cancellationToken);
            return (IReadOnlyList<UserRole>)list;
        }

        public Task<PagedResult<UserRole>> GetPagedUserRolesAsync(int pageIndex = 1, int pageSize = 10, string? search = null, int? userId = null, int? assignedBy = null, DateTime? assignedDate = null, CancellationToken cancellationToken = default)
        {
            return _userRoleRepository.GetPagedUserRolesAsync(pageIndex, pageSize, search, userId, assignedBy, assignedDate, cancellationToken);
        }

        public async Task AddUserRoleAsync(UserRole userRole, CancellationToken cancellationToken = default)
        {
            await _userRoleRepository.AddUserRoleAsync(userRole, cancellationToken);
            try
            {
                if (_activityLogService != null)
                {
                    await _activityLogService.LogAsync(
                        adminUserId: null,
                        action: "Create",
                        oldValue: (UserRole?)null,
                        newValue: userRole,
                        description: $"Gán role cho user: UserId={userRole.UserId}, RoleId={userRole.RoleId}"
                    );
                }
            }
            catch { /* Ignore logging errors */ }
        }

        public async Task<bool> RemoveUserRoleAsync(int userId, int roleId, CancellationToken cancellationToken = default)
        {
            var existing = await _userRoleRepository.GetUserRoleAsync(userId, roleId, cancellationToken);
            var result = await _userRoleRepository.RemoveUserRoleAsync(userId, roleId, cancellationToken);
            try
            {
                if (_activityLogService != null && existing != null)
                {
                    await _activityLogService.LogAsync(
                        adminUserId: null,
                        action: "Delete",
                        oldValue: existing,
                        newValue: (UserRole?)null,
                        description: $"Xóa role khỏi user: UserId={userId}, RoleId={roleId}"
                    );
                }
            }
            catch { /* Ignore logging errors */ }
            return result;
        }
    }
}