// file định nghĩa interface dịch vụ quản lý quyền và vai trò người dùng

using System.Collections.Generic;
using System.Threading.Tasks;
using IPS.DomainEntities.SHTT;
using IPS.DomainEntities.Security;


namespace IPS.BusinessService.Interfaces
{
    public interface IPermissionService
    {
        Task<bool> HasPermissionAsync(int userId, AppPermission permission);
        Task<bool> HasPermissionAsync(int userId, string permissionName);
        // Lấy permission phân trang (hỗ trợ tìm kiếm q và các bộ lọc nâng cao)
        Task<IPS.DomainEntities.Common.PagedResult<IPS.DomainEntities.SHTT.Permission>> GetPagedPermissionsAsync(
            string? q,
            string? displayName,
            bool? isActive,
            System.DateTime? fromDate,
            System.DateTime? toDate,
            int pageIndex = 1,
            int pageSize = 20);
        // (Tùy chọn) Lấy tất cả permissions không phân trang
        Task<IEnumerable<IPS.DomainEntities.SHTT.Permission>> GetAllPermissionsAsync();

}
}
