using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using IPS.BusinessService.Interfaces;
using IPS.DAL.Repositories;
using IPS.DomainEntities.SHTT;
using IPS.DomainEntities.Common;

namespace IPS.BusinessService.Services
{
	public class UserPermissionService : IUserPermissionService
	{
		private readonly IUserPermissionRepository _repository;
		private readonly IAdminActivityLogService? _activityLogService;

		public UserPermissionService(IUserPermissionRepository repository, IAdminActivityLogService? activityLogService = null)
		{
			_repository = repository;
			_activityLogService = activityLogService;
		}

		public async Task<IReadOnlyList<UserPermission>> GetAllUserPermissionsAsync(CancellationToken cancellationToken = default)
		{
			var list = await _repository.GetAllUserPermissionsAsync(cancellationToken);
			return (IReadOnlyList<UserPermission>)list;
		}

		public Task<PagedResult<UserPermission>> GetPagedUserPermissionsAsync(int pageIndex = 1, int pageSize = 10, string? search = null, int? userId = null, int? permissionId = null, int? assignedBy = null, DateTime? assignedDate = null, CancellationToken cancellationToken = default)
		{
			return _repository.GetPagedUserPermissionsAsync(pageIndex, pageSize, search, userId, permissionId, assignedBy, assignedDate, cancellationToken);
		}

		public async Task AddUserPermissionAsync(UserPermission userPermission, CancellationToken cancellationToken = default)
		{
			await _repository.AddUserPermissionAsync(userPermission, cancellationToken);
			try
			{
				if (_activityLogService != null)
				{
					await _activityLogService.LogAsync(
						adminUserId: null,
						action: "Create",
						oldValue: (UserPermission?)null,
						newValue: userPermission,
						description: $"Gán quyền cho user: UserId={userPermission.UserId}, PermissionId={userPermission.PermissionId}"
					);
				}
			}
			catch { /* Ignore logging errors */ }
		}

		public async Task<bool> UpdateUserPermissionAsync(int userId, int originalPermissionId, UserPermission updated, CancellationToken cancellationToken = default)
		{
			var existing = await _repository.GetUserPermissionAsync(userId, originalPermissionId, cancellationToken);
			var result = await _repository.UpdateUserPermissionAsync(userId, originalPermissionId, updated, cancellationToken);
			try
			{
				if (_activityLogService != null && existing != null)
				{
					await _activityLogService.LogAsync(
						adminUserId: null,
						action: "Update",
						oldValue: existing,
						newValue: updated,
						description: $"Sửa quyền của user: UserId={userId}, PermissionId={originalPermissionId}"
					);
				}
			}
			catch { /* Ignore logging errors */ }
			return result;
		}

		public async Task<bool> RemoveUserPermissionAsync(int userId, int permissionId, CancellationToken cancellationToken = default)
		{
			var existing = await _repository.GetUserPermissionAsync(userId, permissionId, cancellationToken);
			var result = await _repository.RemoveUserPermissionAsync(userId, permissionId, cancellationToken);
			try
			{
				if (_activityLogService != null && existing != null)
				{
					await _activityLogService.LogAsync(
						adminUserId: null,
						action: "Delete",
						oldValue: existing,
						newValue: (UserPermission?)null,
						description: $"Xóa quyền khỏi user: UserId={userId}, PermissionId={permissionId}"
					);
				}
			}
			catch { /* Ignore logging errors */ }
			return result;
		}

		public Task<UserPermission?> GetUserPermissionAsync(int userId, int permissionId, CancellationToken cancellationToken = default)
		{
			return _repository.GetUserPermissionAsync(userId, permissionId, cancellationToken);
		}
	}
}
