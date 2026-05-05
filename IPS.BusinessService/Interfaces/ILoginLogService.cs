using IPS.DomainEntities.SHTT;
using System.Threading.Tasks;

namespace IPS.BusinessService.Interfaces
{
    public interface ILoginLogService
    {
        /// <summary>
        /// Ghi lại sự kiện đăng nhập của user
        /// </summary>
        /// <param name="userIpId">ID của user (int)</param>
        /// <param name="ipAddress">Địa chỉ IP</param>
        /// <param name="userAgent">User-Agent từ browser</param>
        /// <param name="source">Nguồn đăng nhập (0=Web, 1=Mobile, v.v.)</param>
        /// <param name="deviceType">Loại thiết bị (0=Desktop, 1=Mobile, 2=Tablet)</param>
        /// <param name="browserUniqueId">ID duy nhất của browser</param>
        /// <param name="ipCountry">Quốc gia của IP</param>
        Task LogLoginAsync(int userIpId, string ipAddress, string userAgent, byte source = 0, byte deviceType = 0, string? browserUniqueId = null, string? ipCountry = null);

        /// <summary>
        /// Lấy lịch sử đăng nhập của user
        /// </summary>
        Task<List<LoginLog>> GetLoginHistoryAsync(int userIpId, int limit = 10);
    }
}
