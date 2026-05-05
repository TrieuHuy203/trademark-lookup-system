using System;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.Tasks;
using IPS.BusinessService.Interfaces;
using IPS.DomainEntities;
using IPS.DomainEntities.SHTT;
using Microsoft.AspNetCore.Http;

namespace IPS.BusinessService.Services
{
    /// <summary>
    /// Service để ghi log các hành động quản trị
    /// </summary>
    public class AdminActivityLogService : IAdminActivityLogService
    {
        private readonly ShttContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AdminActivityLogService(ShttContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _httpContextAccessor = httpContextAccessor;
        }

        /// <summary>
        /// Ghi log hành động quản trị (Generic method)
        /// </summary>
        public async Task LogAsync<T>(
            int? adminUserId,
            string action,
            T? oldValue,
            T? newValue,
            string? description = null,
            string? ipAddress = null) where T : class
        {
            try
            {
                // Tự động lấy adminUserId và ipAddress nếu không được cung cấp
                if (!adminUserId.HasValue || string.IsNullOrEmpty(ipAddress))
                {
                    var contextInfo = GetCurrentUserInfo();
                    adminUserId ??= contextInfo.userId;
                    ipAddress ??= contextInfo.ipAddress;
                }

                // Lấy tên entity từ type
                var entityName = typeof(T).Name;

                // Serialize sang JSON
                var oldJson = oldValue != null ? JsonSerializer.Serialize(oldValue, new JsonSerializerOptions
                {
                    WriteIndented = false,
                    DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
                }) : null;

                var newJson = newValue != null ? JsonSerializer.Serialize(newValue, new JsonSerializerOptions
                {
                    WriteIndented = false,
                    DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
                }) : null;

                // Tạo log entity
                var log = new AdminActivityLog
                {
                    AdminUserId = adminUserId,
                    Action = action,
                    EntityName = entityName,
                    EntityId = TryGetEntityId(oldValue) ?? TryGetEntityId(newValue),
                    OldValues = oldJson,
                    NewValues = newJson,
                    Description = description,
                    IpAddress = ipAddress,
                    TimeCreated = DateTime.Now
                };

                // Lưu vào database
                _context.AdminActivityLogs.Add(log);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                // Log error nhưng không throw exception để không ảnh hưởng business logic
                Console.WriteLine($"[AdminActivityLogService] Error: {ex.Message}");
                // Có thể log vào file hoặc system log nếu cần
            }
        }

        /// <summary>
        /// Ghi log đơn giản với EntityName thủ công
        /// </summary>
        public async Task LogAsync(
            int? adminUserId,
            string action,
            string entityName,
            int? entityId,
            string? oldValues,
            string? newValues,
            string? description = null,
            string? ipAddress = null)
        {
            try
            {
                // Tự động lấy adminUserId và ipAddress nếu không được cung cấp
                if (!adminUserId.HasValue || string.IsNullOrEmpty(ipAddress))
                {
                    var contextInfo = GetCurrentUserInfo();
                    adminUserId ??= contextInfo.userId;
                    ipAddress ??= contextInfo.ipAddress;
                }

                var log = new AdminActivityLog
                {
                    AdminUserId = adminUserId,
                    Action = action,
                    EntityName = entityName,
                    EntityId = entityId,
                    OldValues = oldValues,
                    NewValues = newValues,
                    Description = description,
                    IpAddress = ipAddress,
                    TimeCreated = DateTime.Now
                };

                _context.AdminActivityLogs.Add(log);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                // Log error nhưng không throw exception
                Console.WriteLine($"[AdminActivityLogService] Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Lấy thông tin user hiện tại từ HttpContext
        /// </summary>
        private (int? userId, string? ipAddress) GetCurrentUserInfo()
        {
            int? userId = null;
            string? ipAddress = null;

            try
            {
                var httpContext = _httpContextAccessor?.HttpContext;
                if (httpContext != null)
                {
                    // Lấy User ID từ Claims (giả sử claim type là "sub" hoặc ClaimTypes.NameIdentifier)
                    var userIdClaim = httpContext.User?.FindFirst(ClaimTypes.NameIdentifier) 
                                   ?? httpContext.User?.FindFirst("sub")
                                   ?? httpContext.User?.FindFirst("userId");
                    
                    if (userIdClaim != null && int.TryParse(userIdClaim.Value, out var parsedUserId))
                    {
                        userId = parsedUserId;
                    }

                    // Lấy IP Address
                    ipAddress = httpContext.Connection?.RemoteIpAddress?.ToString();
                    
                    // Nếu đằng sau proxy, lấy từ header X-Forwarded-For
                    if (string.IsNullOrEmpty(ipAddress) || ipAddress == "::1")
                    {
                        ipAddress = httpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault() 
                                 ?? httpContext.Request.Headers["X-Real-IP"].FirstOrDefault()
                                 ?? ipAddress;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[AdminActivityLogService] Error getting user info: {ex.Message}");
            }

            return (userId, ipAddress);
        }

        /// <summary>
        /// Helper method để lấy ID từ entity (nếu có property Id)
        /// </summary>
        private int? TryGetEntityId(object? entity)
        {
            if (entity == null) return null;

            try
            {
                var idProperty = entity.GetType().GetProperty("Id");
                if (idProperty != null)
                {
                    var value = idProperty.GetValue(entity);
                    if (value is int intId) return intId;
                    if (value is long longId) return (int)longId;
                }
            }
            catch
            {
                // Ignore
            }

            return null;
        }
    }
}
