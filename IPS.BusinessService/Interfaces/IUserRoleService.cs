using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using IPS.DomainEntities.SHTT;
using IPS.DomainEntities.Common;
using System.Threading;

namespace IPS.BusinessService.Interfaces
{
    public interface IUserRoleService
    {
        /// <summary>
        /// Lấy tất cả UserRole (chỉ đọc).
        /// </summary>
        Task<IReadOnlyList<UserRole>> GetAllUserRolesAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Lấy danh sách UserRole phân trang, hỗ trợ tìm kiếm theo tên/hiển thị/mô tả role.
        /// </summary>
        Task<PagedResult<UserRole>> GetPagedUserRolesAsync(int pageIndex = 1, int pageSize = 10, string? search = null, int? userId = null, int? assignedBy = null, DateTime? assignedDate = null, CancellationToken cancellationToken = default);
        
            Task AddUserRoleAsync(UserRole userRole, CancellationToken cancellationToken = default);
        
            Task<bool> RemoveUserRoleAsync(int userId, int roleId, CancellationToken cancellationToken = default);
    }
}