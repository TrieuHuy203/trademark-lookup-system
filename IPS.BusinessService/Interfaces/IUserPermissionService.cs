using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using IPS.DomainEntities.SHTT;
using IPS.DomainEntities.Common;

namespace IPS.BusinessService.Interfaces
{
	public interface IUserPermissionService
	{
		Task<IReadOnlyList<UserPermission>> GetAllUserPermissionsAsync(CancellationToken cancellationToken = default);

		Task<PagedResult<UserPermission>> GetPagedUserPermissionsAsync(int pageIndex = 1, int pageSize = 10, string? search = null, int? userId = null, int? permissionId = null, int? assignedBy = null, DateTime? assignedDate = null, CancellationToken cancellationToken = default);

		Task AddUserPermissionAsync(UserPermission userPermission, CancellationToken cancellationToken = default);

		Task<bool> UpdateUserPermissionAsync(int userId, int originalPermissionId, UserPermission updated, CancellationToken cancellationToken = default);

		Task<bool> RemoveUserPermissionAsync(int userId, int permissionId, CancellationToken cancellationToken = default);

		Task<UserPermission?> GetUserPermissionAsync(int userId, int permissionId, CancellationToken cancellationToken = default);
	}
}
