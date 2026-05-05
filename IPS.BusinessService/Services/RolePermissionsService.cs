using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using IPS.BusinessService.Interfaces;
using IPS.DAL.Repositories;
using IPS.DomainEntities.SHTT;

namespace IPS.BusinessService.Services
{
	public class RolePermissionsService : IRolePermissionsService
	{
		private readonly IRolePermissionsRepository _repo;
		private readonly IAdminActivityLogService? _activityLogService;

		public RolePermissionsService(IRolePermissionsRepository repo, IAdminActivityLogService? activityLogService = null)
		{
			_repo = repo;
			_activityLogService = activityLogService;
		}

		public Task<IReadOnlyList<RolePermission>> GetAllAsync(CancellationToken cancellationToken = default)
		{
			return _repo.GetAllAsync(cancellationToken);
		}

		public Task<IReadOnlyList<RolePermission>> GetByRoleIdAsync(int roleId, CancellationToken cancellationToken = default)
		{
			return _repo.GetByRoleIdAsync(roleId, cancellationToken);
		}

		public Task<IPS.DomainEntities.Common.PagedResult<RolePermission>> GetPagedAsync(int pageIndex = 1, int pageSize = 10,
			string? roleName = null, string? permissionName = null, int? roleId = null, int? permissionId = null,
			int? assignedBy = null, System.DateTime? fromDate = null, System.DateTime? toDate = null, CancellationToken cancellationToken = default)
		{
			return _repo.GetPagedAsync(pageIndex, pageSize, roleName, permissionName, roleId, permissionId, assignedBy, fromDate, toDate, cancellationToken);
		}

		public async Task AddAsync(RolePermission rp, CancellationToken cancellationToken = default)
		{
			await _repo.AddAsync(rp, cancellationToken);
			try
			{
				if (_activityLogService != null)
				{
					await _activityLogService.LogAsync(
						adminUserId: null,
						action: "Create",
						oldValue: (RolePermission?)null,
						newValue: rp,
						description: $"Gán quyền cho role: RoleId={rp.RoleId}, PermissionId={rp.PermissionId}"
					);
				}
			}
			catch { /* Ignore logging errors */ }
		}

		public async Task<bool> RemoveAsync(int roleId, int permissionId, CancellationToken cancellationToken = default)
		{
			var existing = await _repo.GetAsync(roleId, permissionId, cancellationToken);
			var result = await _repo.RemoveAsync(roleId, permissionId, cancellationToken);
			try
			{
				if (_activityLogService != null && existing != null)
				{
					await _activityLogService.LogAsync(
						adminUserId: null,
						action: "Delete",
						oldValue: existing,
						newValue: (RolePermission?)null,
						description: $"Xóa quyền khỏi role: RoleId={roleId}, PermissionId={permissionId}"
					);
				}
			}
			catch { /* Ignore logging errors */ }
			return result;
		}

		public Task<bool> ExistsAsync(int roleId, int permissionId, CancellationToken cancellationToken = default)
		{
			return _repo.ExistsAsync(roleId, permissionId, cancellationToken);
		}

		public Task<RolePermission?> GetAsync(int roleId, int permissionId, CancellationToken cancellationToken = default)
		{
			return _repo.GetAsync(roleId, permissionId, cancellationToken);
		}
	}
}
