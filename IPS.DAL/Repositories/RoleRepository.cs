using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using IPS.DomainEntities;
using IPS.DomainEntities.SHTT;
using IPS.DomainEntities.Common;

namespace IPS.DAL.Repositories
{
    public class RoleRepository
    {
        private readonly ShttContext _context;

        public RoleRepository(ShttContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<PagedResult<Role>> GetPagedRolesAsync(string? q, string? displayName, bool? isSystem, DateTime? fromDate, DateTime? toDate, int pageIndex = 1, int pageSize = 10)
        {
            if (pageIndex <= 0) pageIndex = 1;
            if (pageSize <= 0) pageSize = 10;

            var baseQuery = _context.Roles.AsNoTracking().AsQueryable();

            // isSystem filter
            if (isSystem.HasValue)
            {
                baseQuery = baseQuery.Where(r => r.IsSystem == isSystem.Value);
            }

            // Free-text q searches Name and DisplayName
            if (!string.IsNullOrWhiteSpace(q))
            {
                var fq = q.Trim().ToLower();
                baseQuery = baseQuery.Where(r => (r.Name != null && r.Name.ToLower().Contains(fq)) || (r.DisplayName != null && r.DisplayName.ToLower().Contains(fq)));
            }

            // displayName filter (contains)
            if (!string.IsNullOrWhiteSpace(displayName))
            {
                var fd = displayName.Trim().ToLower();
                baseQuery = baseQuery.Where(r => r.DisplayName != null && r.DisplayName.ToLower().Contains(fd));
            }

            // date range filters on CreatedAt
            if (fromDate.HasValue)
            {
                baseQuery = baseQuery.Where(r => r.CreatedAt >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                var dt = toDate.Value.Date.AddDays(1).AddTicks(-1);
                baseQuery = baseQuery.Where(r => r.CreatedAt <= dt);
            }

            var total = await baseQuery.CountAsync();

            var data = await baseQuery
                .OrderBy(r => r.Name)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Role>(pageSize, pageIndex, data, total);
        }

        public async Task<System.Collections.Generic.IReadOnlyCollection<Role>> GetAllRolesAsync()
        {
            return await _context.Roles.AsNoTracking().OrderBy(r => r.Name).ToListAsync();
        }

        public async Task<Role?> GetRoleByIdAsync(int id)
        {
            return await _context.Roles.FirstOrDefaultAsync(r => r.Id == id);
        }

        // Upsert a Role (create or update)
        public async Task UpsertRoleAsync(Role role)
        {
            if (role == null) throw new ArgumentNullException(nameof(role));

            var existing = await _context.Roles.FirstOrDefaultAsync(r => r.Id == role.Id);

            if (existing == null)
            {
                var duplicateName = await _context.Roles.AnyAsync(r => r.Name == role.Name);
                if (duplicateName)
                {
                    throw new InvalidOperationException("Tên vai trò đã tồn tại.");
                }

                role.CreatedAt = role.CreatedAt == default ? DateTime.UtcNow : role.CreatedAt;
                _context.Roles.Add(role);
            }
            else
            {
                if (!string.Equals(existing.Name, role.Name, StringComparison.OrdinalIgnoreCase))
                {
                    var duplicateName = await _context.Roles.AnyAsync(r => r.Name == role.Name && r.Id != role.Id);
                    if (duplicateName)
                    {
                        throw new InvalidOperationException("Tên vai trò đã tồn tại.");
                    }

                    existing.Name = role.Name;
                }

                // Update modifiable fields
                existing.DisplayName = role.DisplayName;
                existing.Description = role.Description;
                existing.IsSystem = role.IsSystem;
                existing.UpdatedAt = DateTime.UtcNow;
                _context.Roles.Update(existing);
            }

            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Remove a role and related assignments (role-permissions, user-roles).
        /// Returns true if removed, false if not found or protected.
        /// </summary>
        public async Task<bool> RemoveRoleAsync(int id)
        {
            var role = await _context.Roles.FirstOrDefaultAsync(r => r.Id == id);
            if (role == null) return false;

            // Prevent deleting system roles
            if (role.IsSystem) return false;

            // Remove role-permissions
            var rps = _context.RolePermissions.Where(rp => rp.RoleId == id);
            _context.RolePermissions.RemoveRange(rps);

            // Remove user-roles
            var urs = _context.UserRoles.Where(ur => ur.RoleId == id);
            _context.UserRoles.RemoveRange(urs);

            // Remove the role
            _context.Roles.Remove(role);

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
