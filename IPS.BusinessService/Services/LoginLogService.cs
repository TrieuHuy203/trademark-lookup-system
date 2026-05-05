using IPS.BusinessService.Interfaces;
using IPS.DAL;
using IPS.DomainEntities;
using IPS.DomainEntities.SHTT;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace IPS.BusinessService.Services
{
    public class LoginLogService : ILoginLogService
    {
        private readonly ShttContext _dbContext;
        private readonly ILogger<LoginLogService> _logger;

        public LoginLogService(ShttContext dbContext, ILogger<LoginLogService> logger)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task LogLoginAsync(int userIpId, string ipAddress, string userAgent, byte source = 0, byte deviceType = 0, string? browserUniqueId = null, string? ipCountry = null)
        {
            try
            {
                _logger.LogInformation("🔍 [LoginLogService] Starting LogLoginAsync - UserIpId: {UserIpId}, IP: {IpAddress}", userIpId, ipAddress);

                var log = new LoginLog
                {
                    UserIpid = userIpId,
                    TimeCreated = DateTime.UtcNow,
                    Ip = ipAddress ?? string.Empty,
                    Source = source,
                    UserAgent = userAgent ?? string.Empty,
                    DeviceType = deviceType,
                    BrowserUniqueId = browserUniqueId,
                    Ipcountry = ipCountry
                };

                _dbContext.LoginLogs.Add(log);
                _logger.LogInformation("✅ [LoginLogService] LoginLog object added to DbContext");

                await _dbContext.SaveChangesAsync();
                _logger.LogInformation("✅ [LoginLogService] SaveChangesAsync completed - Login logged for user {UserIpId} from IP {IpAddress}", userIpId, ipAddress);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ [LoginLogService] Error logging login for user {UserIpId}: {Message}", userIpId, ex.Message);
                // Không throw - chỉ log, vì đây là non-critical operation
            }
        }

        public async Task<List<LoginLog>> GetLoginHistoryAsync(int userIpId, int limit = 10)
        {
            try
            {
                return await Task.Run(() =>
                {
                    return _dbContext.LoginLogs
                        .Where(l => l.UserIpid == userIpId)
                        .OrderByDescending(l => l.TimeCreated)
                        .Take(limit)
                        .ToList();
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving login history for user {UserIpId}", userIpId);
                return new List<LoginLog>();
            }
        }
    }
}
