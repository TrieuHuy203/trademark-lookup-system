using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using IPS.BusinessService.Interfaces;
using IPS.DAL.Repositories;
using IPS.DomainEntities.SHTT;
using IPS.DomainEntities.Security;
using IPS.DomainEntities.Common;

namespace IPS.BusinessService.Services
{
    /// <summary>
    /// Dịch vụ quản lý Permissions
    /// Chỉ triển khai các phương thức lấy danh sách quyền (list & search).
    /// Không chứa logic gán/xóa quyền hay role.
    /// </summary>
    public class PermissionService : IPermissionService
    {
        private readonly PermissionRepository _repo;

        /// <summary>
        /// Constructor: inject repository PermissionRepository
        /// </summary>
        /// <param name="repo">Repository quyền</param>
        public PermissionService(PermissionRepository repo)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
        }

        /// <summary>
        /// Lấy danh sách permissions có phân trang và tìm kiếm
        /// </summary>
        /// <param name="q">Từ khóa tìm kiếm chung (Name hoặc DisplayName)</param>
        /// <param name="displayName">Tìm kiếm theo DisplayName</param>
        /// <param name="isActive">Chỉ lấy quyền active nếu true</param>
        /// <param name="fromDate">Lọc từ ngày</param>
        /// <param name="toDate">Lọc đến ngày</param>
        /// <param name="pageIndex">Trang hiện tại (bắt đầu từ 1)</param>
        /// <param name="pageSize">Số bản ghi mỗi trang</param>
        /// <returns>PagedResult<Permission></returns>
        public async Task<PagedResult<Permission>> GetPagedPermissionsAsync(
            string? q,
            string? displayName,
            bool? isActive,
            DateTime? fromDate,
            DateTime? toDate,
            int pageIndex = 1,
            int pageSize = 20)
        {
            return await _repo.GetPagedPermissionsAsync(q, displayName, isActive, fromDate, toDate, pageIndex, pageSize);
        }

        /// <summary>
        /// Lấy toàn bộ permissions (không phân trang)
        /// </summary>
        /// <returns>Danh sách tất cả permissions</returns>
        public async Task<IEnumerable<Permission>> GetAllPermissionsAsync()
        {
            // Gọi GetPagedPermissionsAsync với pageSize = int.MaxValue để lấy toàn bộ
            var paged = await _repo.GetPagedPermissionsAsync(null, null, null, null, null, 1, int.MaxValue);
            return paged.Data;
        }

        /// <summary>
        /// Kiểm tra quyền theo tên (string). Gọi repository để kiểm tra trực tiếp hoặc qua role.
        /// </summary>
        public async Task<bool> HasPermissionAsync(int userId, string permissionName)
        {
            return await _repo.UserHasPermissionAsync(userId, permissionName);
        }

        /// <summary>
        /// Kiểm tra quyền theo enum AppPermission - chuyển sang tên bằng extension GetName().
        /// </summary>
        public async Task<bool> HasPermissionAsync(int userId, AppPermission permission)
        {
            var name = permission.GetName();
            return await HasPermissionAsync(userId, name);
        }



       
		
    }
}
		