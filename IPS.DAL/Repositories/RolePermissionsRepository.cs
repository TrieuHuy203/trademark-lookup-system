using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using IPS.DomainEntities;
using IPS.DomainEntities.SHTT;
using IPS.DomainEntities.Common;

namespace IPS.DAL.Repositories
{
	public interface IRolePermissionsRepository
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

	public class RolePermissionsRepository : IRolePermissionsRepository
	{
		private readonly ShttContext _context;

		public RolePermissionsRepository(ShttContext context)
		{
			_context = context;
		}

		public async Task<IReadOnlyList<RolePermission>> GetAllAsync(CancellationToken cancellationToken = default)
		{
			return await _context.RolePermissions
								 .AsNoTracking()
								 .Include(rp => rp.Role)
								 .Include(rp => rp.Permission)
								 .ToListAsync(cancellationToken);
		}

		public async Task<IReadOnlyList<RolePermission>> GetByRoleIdAsync(int roleId, CancellationToken cancellationToken = default)
		{
			return await _context.RolePermissions
								 .AsNoTracking()
								 .Where(rp => rp.RoleId == roleId)
								 .Include(rp => rp.Permission)
								 .Include(rp => rp.Role)
								 .ToListAsync(cancellationToken);
		}

		public async Task<IPS.DomainEntities.Common.PagedResult<RolePermission>> GetPagedAsync(int pageIndex = 1, int pageSize = 10,
			string? roleName = null, string? permissionName = null, int? roleId = null, int? permissionId = null,
			int? assignedBy = null, System.DateTime? fromDate = null, System.DateTime? toDate = null, CancellationToken cancellationToken = default)
		{
			var query = _context.RolePermissions
					.AsNoTracking()
					.Include(rp => rp.Role)
					.Include(rp => rp.Permission)
					.Include(rp => rp.AssignedByUser)
					.AsQueryable();

			if (roleId.HasValue) query = query.Where(rp => rp.RoleId == roleId.Value);
			if (permissionId.HasValue) query = query.Where(rp => rp.PermissionId == permissionId.Value);
			if (!string.IsNullOrWhiteSpace(roleName)) query = query.Where(rp => ((rp.Role != null ? (rp.Role.DisplayName ?? rp.Role.Name) : string.Empty)).Contains(roleName));
			if (!string.IsNullOrWhiteSpace(permissionName)) query = query.Where(rp => ((rp.Permission != null ? (rp.Permission.DisplayName ?? rp.Permission.Name) : string.Empty)).Contains(permissionName));
			if (assignedBy.HasValue) query = query.Where(rp => rp.AssignedBy == assignedBy.Value);
			if (fromDate.HasValue) query = query.Where(rp => rp.CreatedAt >= fromDate.Value.Date);
			if (toDate.HasValue) query = query.Where(rp => rp.CreatedAt <= toDate.Value.Date.AddDays(1).AddTicks(-1));

			var total = await query.CountAsync(cancellationToken);
			var data = await query.OrderByDescending(rp => rp.CreatedAt)
					.Skip((pageIndex - 1) * pageSize)
					.Take(pageSize)
					.ToListAsync(cancellationToken);

			return new IPS.DomainEntities.Common.PagedResult<RolePermission>(pageSize, pageIndex, data, total);
		}
 

 // <summary>		/// Adds a new RolePermission if it does not already exist.
		/// </summary>
		
		public async Task AddAsync(RolePermission rp, CancellationToken cancellationToken = default)
		{
			if (rp == null) return;
			var exists = await _context.RolePermissions.AnyAsync(x => x.RoleId == rp.RoleId && x.PermissionId == rp.PermissionId, cancellationToken);
			if (exists) return;
			_context.RolePermissions.Add(rp);
			await _context.SaveChangesAsync(cancellationToken);
		}

		public async Task<bool> RemoveAsync(int roleId, int permissionId, CancellationToken cancellationToken = default)
		{
			var entity = await _context.RolePermissions.FirstOrDefaultAsync(rp => rp.RoleId == roleId && rp.PermissionId == permissionId, cancellationToken);
			if (entity == null) return false;
			_context.RolePermissions.Remove(entity);
			await _context.SaveChangesAsync(cancellationToken);
			return true;
		}

		public async Task<bool> ExistsAsync(int roleId, int permissionId, CancellationToken cancellationToken = default)
		{
			return await _context.RolePermissions.AnyAsync(x => x.RoleId == roleId && x.PermissionId == permissionId, cancellationToken);
		}
// <summary>
		/// Gets a specific RolePermission by roleId and permissionId.
		/// </summary>
		public async Task<RolePermission?> GetAsync(int roleId, int permissionId, CancellationToken cancellationToken = default)
		{
			return await _context.RolePermissions
					.Include(rp => rp.Role)
					.Include(rp => rp.Permission)
					.Include(rp => rp.AssignedByUser)
					.FirstOrDefaultAsync(rp => rp.RoleId == roleId && rp.PermissionId == permissionId, cancellationToken);
		}
	}
}
