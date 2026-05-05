using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using IPS.DomainEntities.SHTT;

namespace IPS.BusinessService.Interfaces
{
	public interface IRolePermissionsService
	{
		Task<IReadOnlyList<RolePermission>> GetAllAsync(CancellationToken cancellationToken = default);
		Task<IReadOnlyList<RolePermission>> GetByRoleIdAsync(int roleId, CancellationToken cancellationToken = default);
		Task<IPS.DomainEntities.Common.PagedResult<RolePermission>> GetPagedAsync(int pageIndex = 1, int pageSize = 10,
			string? roleName = null, string? permissionName = null, int? roleId = null, int? permissionId = null,
			int? assignedBy = null, System.DateTime? fromDate = null, System.DateTime? toDate = null, CancellationToken cancellationToken = default);
		Task AddAsync(RolePermission rp, CancellationToken cancellationToken = default);
		Task<bool> RemoveAsync(int roleId, int permissionId, CancellationToken cancellationToken = default);
		Task<bool> ExistsAsync(int roleId, int permissionId, CancellationToken cancellationToken = default);
		Task<RolePermission?> GetAsync(int roleId, int permissionId, CancellationToken cancellationToken = default);
	}
}
