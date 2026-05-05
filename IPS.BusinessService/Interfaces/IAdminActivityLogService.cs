using System.Threading.Tasks;

namespace IPS.BusinessService.Interfaces
{
    /// <summary>
    /// Interface cho Admin Activity Log Service
    /// </summary>
    public interface IAdminActivityLogService
    {
        /// <summary>
        /// Ghi log hành động quản trị (Generic method)
        /// </summary>
        /// <typeparam name="T">Type của entity</typeparam>
        /// <param name="adminUserId">ID của admin thực hiện</param>
        /// <param name="action">Loại hành động: "Create", "Update", "Delete"</param>
        /// <param name="oldValue">Giá trị cũ (trước khi thay đổi)</param>
        /// <param name="newValue">Giá trị mới (sau khi thay đổi)</param>
        /// <param name="description">Mô tả chi tiết (optional)</param>
        /// <param name="ipAddress">IP address của admin (optional)</param>
        /// <returns></returns>
        Task LogAsync<T>(
            int? adminUserId, 
            string action, 
            T? oldValue, 
            T? newValue, 
            string? description = null,
            string? ipAddress = null) where T : class;

        /// <summary>
        /// Ghi log đơn giản với EntityName thủ công
        /// </summary>
        Task LogAsync(
            int? adminUserId,
            string action,
            string entityName,
            int? entityId,
            string? oldValues,
            string? newValues,
            string? description = null,
            string? ipAddress = null);
    }
}
