using IPS.DomainEntities;
using IPS.DomainEntities.SHTT;
using IPS.DomainEntities.Common;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace IPS.DAL.Repositories
{
    public interface IUserPermissionRepository
    {
        Task<List<UserPermission>> GetAllUserPermissionsAsync(CancellationToken cancellationToken = default);

        Task<PagedResult<UserPermission>> GetPagedUserPermissionsAsync(int pageIndex, int pageSize, string? search = null, int? userId = null, int? permissionId = null, int? assignedBy = null, DateTime? assignedDate = null, CancellationToken cancellationToken = default);

        Task AddUserPermissionAsync(UserPermission userPermission, CancellationToken cancellationToken = default);

        Task<bool> UpdateUserPermissionAsync(int userId, int originalPermissionId, UserPermission updated, CancellationToken cancellationToken = default);

        Task<bool> RemoveUserPermissionAsync(int userId, int permissionId, CancellationToken cancellationToken = default);

        Task<UserPermission?> GetUserPermissionAsync(int userId, int permissionId, CancellationToken cancellationToken = default);
    }

    public class UserPermissionRepository : IUserPermissionRepository
    {
        private readonly ShttContext _context;

        public UserPermissionRepository(ShttContext context)
        {
            _context = context;
        }

        public async Task<List<UserPermission>> GetAllUserPermissionsAsync(CancellationToken cancellationToken = default)
        {
            return await _context.UserPermissions.AsNoTracking().Include(up => up.Permission).ToListAsync(cancellationToken);
        }

        public async Task<PagedResult<UserPermission>> GetPagedUserPermissionsAsync(int pageIndex, int pageSize, string? search = null, int? userId = null, int? permissionId = null, int? assignedBy = null, DateTime? assignedDate = null, CancellationToken cancellationToken = default)
        {
            if (pageIndex < 1) pageIndex = 1;
            if (pageSize < 1) pageSize = 10;

            var query = _context.UserPermissions.AsNoTracking().Include(up => up.Permission).AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var pattern = $"%{search}%";
                query = query.Where(up => (up.Permission != null) && (
                    EF.Functions.Like(up.Permission.Name, pattern) ||
                    EF.Functions.Like(up.Permission.DisplayName ?? string.Empty, pattern) ||
                    EF.Functions.Like(up.Permission.Description ?? string.Empty, pattern)
                ));
            }

            if (userId.HasValue)
            {
                query = query.Where(up => up.UserId == userId.Value);
            }

            if (permissionId.HasValue)
            {
                query = query.Where(up => up.PermissionId == permissionId.Value);
            }

            if (assignedBy.HasValue)
            {
                query = query.Where(up => up.AssignedBy == assignedBy.Value);
            }

            if (assignedDate.HasValue)
            {
                var start = assignedDate.Value.Date;
                var end = start.AddDays(1);
                query = query.Where(up => up.AssignedAt >= start && up.AssignedAt < end);
            }

            var total = await query.CountAsync(cancellationToken);

            var data = await query.OrderBy(up => up.Permission != null ? up.Permission.Name : string.Empty)
                                  .Skip((pageIndex - 1) * pageSize)
                                  .Take(pageSize)
                                  .ToListAsync(cancellationToken);

            return new PagedResult<UserPermission>(pageSize, pageIndex, data, total);
        }

        public async Task AddUserPermissionAsync(UserPermission userPermission, CancellationToken cancellationToken = default)
        {
            if (userPermission == null) throw new ArgumentNullException(nameof(userPermission));

            var exists = await _context.UserPermissions.AnyAsync(up => up.UserId == userPermission.UserId && up.PermissionId == userPermission.PermissionId, cancellationToken);
            if (exists) return;

            _context.UserPermissions.Add(userPermission);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<bool> UpdateUserPermissionAsync(int userId, int originalPermissionId, UserPermission updated, CancellationToken cancellationToken = default)
        {
            if (updated == null) throw new ArgumentNullException(nameof(updated));

            // If permission id unchanged, update flags
            if (originalPermissionId == updated.PermissionId)
            {
                var entity = await _context.UserPermissions.FirstOrDefaultAsync(up => up.UserId == userId && up.PermissionId == originalPermissionId, cancellationToken);
                if (entity == null) return false;
                entity.IsAllowed = updated.IsAllowed;
                entity.AssignedAt = updated.AssignedAt;
                entity.AssignedBy = updated.AssignedBy;
                _context.UserPermissions.Update(entity);
                await _context.SaveChangesAsync(cancellationToken);
                return true;
            }

            // Permission changed -> remove old and add new (avoid changing PK directly)
            var old = await _context.UserPermissions.FirstOrDefaultAsync(up => up.UserId == userId && up.PermissionId == originalPermissionId, cancellationToken);
            if (old != null)
            {
                _context.UserPermissions.Remove(old);
            }

            // if new already exists, just update its flags
            var newEntity = await _context.UserPermissions.FirstOrDefaultAsync(up => up.UserId == userId && up.PermissionId == updated.PermissionId, cancellationToken);
            if (newEntity != null)
            {
                newEntity.IsAllowed = updated.IsAllowed;
                newEntity.AssignedAt = updated.AssignedAt;
                newEntity.AssignedBy = updated.AssignedBy;
                _context.UserPermissions.Update(newEntity);
            }
            else
            {
                _context.UserPermissions.Add(updated);
            }

            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<bool> RemoveUserPermissionAsync(int userId, int permissionId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.UserPermissions.FirstOrDefaultAsync(up => up.UserId == userId && up.PermissionId == permissionId, cancellationToken);
            if (entity == null) return false;
            _context.UserPermissions.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<UserPermission?> GetUserPermissionAsync(int userId, int permissionId, CancellationToken cancellationToken = default)
        {
            return await _context.UserPermissions.AsNoTracking().Include(up => up.Permission).FirstOrDefaultAsync(up => up.UserId == userId && up.PermissionId == permissionId, cancellationToken);
        }
    }
}
