using IPS.DomainEntities;
using IPS.DomainEntities.SHTT;
using IPS.DomainEntities.Common;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;

namespace IPS.DAL.Repositories
{
    public interface IUserRoleRepository
    {
        Task<List<UserRole>> GetAllUserRolesAsync(CancellationToken cancellationToken = default);
        Task<PagedResult<UserRole>> GetPagedUserRolesAsync(int pageIndex, int pageSize, string? search = null, int? userId = null, int? assignedBy = null, DateTime? assignedDate = null, CancellationToken cancellationToken = default);

        Task<UserRole?> GetUserRoleAsync(int userId, int roleId, CancellationToken cancellationToken = default);

        Task AddUserRoleAsync(UserRole userRole, CancellationToken cancellationToken = default);

        Task<bool> RemoveUserRoleAsync(int userId, int roleId, CancellationToken cancellationToken = default);
    }

    public class UserRoleRepository : IUserRoleRepository
    {
        private readonly ShttContext _context;

        public UserRoleRepository(ShttContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Lấy tất cả tài khoản được gán vai trò (chỉ đọc).
        /// </summary>
        public async Task<List<UserRole>> GetAllUserRolesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.UserRoles
                                 .AsNoTracking()
                                 .ToListAsync(cancellationToken);
        }

        /// <summary>
        /// Lấy danh sách phân trang theo tìm kiếm (server-side paging).
        /// </summary>
        public async Task<PagedResult<UserRole>> GetPagedUserRolesAsync(int pageIndex, int pageSize, string? search = null, int? userId = null, int? assignedBy = null, DateTime? assignedDate = null, CancellationToken cancellationToken = default)
        {
            if (pageIndex < 1) pageIndex = 1;
            if (pageSize < 1) pageSize = 10;

            var query = _context.UserRoles.AsNoTracking().Include(ur => ur.Role).AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                string pattern = $"%{search}%";
                query = query.Where(r => (r.Role != null) && (
                    EF.Functions.Like(r.Role.Name, pattern) ||
                    EF.Functions.Like(r.Role.DisplayName ?? string.Empty, pattern) ||
                    EF.Functions.Like(r.Role.Description ?? string.Empty, pattern)
                ));
            }

            if (userId.HasValue)
            {
                query = query.Where(r => r.UserId == userId.Value);
            }

            if (assignedBy.HasValue)
            {
                query = query.Where(r => r.AssignedBy == assignedBy.Value);
            }

            if (assignedDate.HasValue)
            {
                var start = assignedDate.Value.Date;
                var end = start.AddDays(1);
                query = query.Where(r => r.AssignedAt >= start && r.AssignedAt < end);
            }

            var total = await query.CountAsync(cancellationToken);

            var data = await query
                .OrderBy(r => r.Role != null ? r.Role.Name : string.Empty)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return new PagedResult<UserRole>(pageSize, pageIndex, data, total);
        }

        public async Task AddUserRoleAsync(UserRole userRole, CancellationToken cancellationToken = default)
        {
            if (userRole == null) throw new ArgumentNullException(nameof(userRole));

            // avoid duplicates
            var exists = await _context.UserRoles.AnyAsync(ur => ur.UserId == userRole.UserId && ur.RoleId == userRole.RoleId, cancellationToken);
            if (exists) return;

            _context.UserRoles.Add(userRole);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<UserRole?> GetUserRoleAsync(int userId, int roleId, CancellationToken cancellationToken = default)
        {
            return await _context.UserRoles.AsNoTracking().FirstOrDefaultAsync(ur => ur.UserId == userId && ur.RoleId == roleId, cancellationToken);
        }

        public async Task<bool> RemoveUserRoleAsync(int userId, int roleId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.UserRoles.FirstOrDefaultAsync(ur => ur.UserId == userId && ur.RoleId == roleId, cancellationToken);
            if (entity == null) return false;
            _context.UserRoles.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}