using System;                       // Dùng cho Exception, DateTime
using System.Collections.Generic;   // Dùng cho ICollection, IReadOnlyCollection
using System.Linq;                  // Dùng cho LINQ methods (Where, Select, Distinct)
using System.Threading.Tasks;       // Dùng cho Task / async
using IPS.DomainEntities;           // Namespace chung (chứa ShttContext)
using IPS.DomainEntities.SHTT;      // Namespace chứa entity Permission, UserPermission, UserRole,...
using Microsoft.EntityFrameworkCore; // Dùng cho EF Core (DbContext, AsNoTracking, Include, AnyAsync,...)
using IPS.DomainEntities.Common;    // PagedResult

namespace IPS.DAL.Repositories
{
    // Repository chịu trách nhiệm các truy vấn liên quan tới phân quyền (RBAC)
    public class PermissionRepository
    {
        // Biến để truy cập DbContext (ShttContext chứa DbSet<T> cho các bảng)
        private readonly ShttContext _context;

        // Constructor: inject ShttContext từ DI container
        public PermissionRepository(ShttContext context)
        {
            // Nếu context truyền vào là null thì ném ArgumentNullException
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        // [chức nang tìm kiếm] Lấy một Permission theo tên (ví dụ "Voucher.Edit")
        public async Task<Permission?> GetPermissionByNameAsync(string permissionName)
        {
            if (string.IsNullOrWhiteSpace(permissionName)) return null;
            return await _context.Permissions.AsNoTracking().FirstOrDefaultAsync(p => p.Name == permissionName);
        }




        // Lấy tất cả permission đang active (IsActive = true)
        public async Task<IReadOnlyCollection<Permission>> GetAllPermissionsAsync()
        {
            return await _context.Permissions // truy cập bảng Permissions trong DB.
                .AsNoTracking() // 
                .Where(p => p.IsActive) // lọc chỉ lấy permission đang active
                .OrderBy(p => p.Name)  // sắp xếp theo tên permission
                .ToListAsync(); // trả về danh sách kết quả dưới dạng List<Permission>
        }




        // Lấy permission phân trang + tìm kiếm (dùng cho UI list)
        // Note: deduplicate by Permission.Name to avoid duplicate entries shown in UI
        public async Task<PagedResult<Permission>> GetPagedPermissionsAsync(string? q, string? displayName, bool? isActive, DateTime? fromDate, DateTime? toDate, int pageIndex = 1, int pageSize = 10)
        {
            if (pageIndex <= 0) pageIndex = 1;
            if (pageSize <= 0) pageSize = 10;

            var baseQuery = _context.Permissions.AsNoTracking().AsQueryable();

            // Apply isActive filter if provided, otherwise default to active only
            if (isActive.HasValue)
            {
                baseQuery = baseQuery.Where(p => p.IsActive == isActive.Value);
            }
            else
            {
                baseQuery = baseQuery.Where(p => p.IsActive);
            }

            // Free-text search q (search in Name and DisplayName)
            if (!string.IsNullOrWhiteSpace(q))
            {
                var fq = q.Trim().ToLower();
                baseQuery = baseQuery.Where(p => (p.Name != null && p.Name.ToLower().Contains(fq))
                                      || (p.DisplayName != null && p.DisplayName.ToLower().Contains(fq)));
            }

            // DisplayName exact/contains filter
            if (!string.IsNullOrWhiteSpace(displayName))
            {
                var fd = displayName.Trim().ToLower();
                baseQuery = baseQuery.Where(p => p.DisplayName != null && p.DisplayName.ToLower().Contains(fd));
            }

            // Date range filter on CreatedAt
            if (fromDate.HasValue)
            {
                baseQuery = baseQuery.Where(p => p.CreatedAt >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                // include entire day for toDate by setting time to end of day
                var dt = toDate.Value.Date.AddDays(1).AddTicks(-1);
                baseQuery = baseQuery.Where(p => p.CreatedAt <= dt);
            }

            // Deduplicate by Name: pick the min Id per Name then load those entities
            var idsQuery = baseQuery
                .GroupBy(p => p.Name)
                .Select(g => g.Min(p => p.Id));

            var dedupQuery = _context.Permissions.AsNoTracking()
                .Where(p => idsQuery.Contains(p.Id));

            var total = await dedupQuery.CountAsync();

            var data = await dedupQuery
                .OrderBy(p => p.Name)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Permission>(pageSize, pageIndex, data, total);
        }


        // Kiểm tra user có permission theo tên hay không (kiểm tra trực tiếp và qua role)
        public async Task<bool> UserHasPermissionAsync(int userId, string permissionName)
        {
            if (string.IsNullOrWhiteSpace(permissionName)) return false;

            var permission = await GetPermissionByNameAsync(permissionName);
            if (permission == null) return false;

            var pid = permission.Id;
            // Nếu user có entry trong UserPermissions cho permission này -> tôn trọng ghi đè (override)
            var userEntry = await _context.UserPermissions
                .AsNoTracking()
                .FirstOrDefaultAsync(up => up.UserId == userId && up.PermissionId == pid);

            if (userEntry != null)
            {
                return userEntry.IsAllowed;
            }

            // Nếu không có ghi đè, kiểm tra qua role: user có role nào có permission này không?
            var viaRole = await (from ur in _context.UserRoles
                                 join rp in _context.RolePermissions on ur.RoleId equals rp.RoleId
                                 where ur.UserId == userId && rp.PermissionId == pid
                                 select rp)
                                 .AnyAsync();

            return viaRole;
        }
 

       
    }
}
