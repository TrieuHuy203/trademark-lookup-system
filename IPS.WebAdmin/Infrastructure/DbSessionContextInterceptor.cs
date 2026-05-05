using System;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace IPS.WebAdmin.Infrastructure
{
    public class DbSessionContextInterceptor : DbConnectionInterceptor
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public DbSessionContextInterceptor(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private (string userId, string ip) GetContextValues()
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext == null) return (null, null);

            var user = httpContext.User;
            string userId = null;

            userId = user?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                     ?? user?.FindFirst("id")?.Value
                     ?? user?.FindFirst("sub")?.Value;

            var ip = httpContext.Connection?.RemoteIpAddress?.ToString();

            return (userId, ip);
        }

        private void SetSessionContext(DbConnection connection)
        {
            try
            {
                var (userId, ip) = GetContextValues();
                if (string.IsNullOrEmpty(userId) && string.IsNullOrEmpty(ip)) return;

                if (!string.IsNullOrEmpty(userId))
                {
                    using var cmd = connection.CreateCommand();
                    cmd.CommandText = "EXEC sp_set_session_context @key, @value, @read_only = 0;";
                    var pKey = cmd.CreateParameter(); pKey.ParameterName = "@key"; pKey.Value = "CurrentUserId";
                    var pVal = cmd.CreateParameter(); pVal.ParameterName = "@value"; pVal.Value = userId;
                    cmd.Parameters.Add(pKey); cmd.Parameters.Add(pVal);
                    cmd.ExecuteNonQuery();
                }

                if (!string.IsNullOrEmpty(ip))
                {
                    using var cmd = connection.CreateCommand();
                    cmd.CommandText = "EXEC sp_set_session_context @key, @value, @read_only = 0;";
                    var pKey = cmd.CreateParameter(); pKey.ParameterName = "@key"; pKey.Value = "CurrentUserIp";
                    var pVal = cmd.CreateParameter(); pVal.ParameterName = "@value"; pVal.Value = ip;
                    cmd.Parameters.Add(pKey); cmd.Parameters.Add(pVal);
                    cmd.ExecuteNonQuery();
                }
            }
            catch
            {
                // don't break DB operations if setting session context fails
            }
        }

        private async Task SetSessionContextAsync(DbConnection connection, CancellationToken cancellationToken)
        {
            try
            {
                var (userId, ip) = GetContextValues();
                if (string.IsNullOrEmpty(userId) && string.IsNullOrEmpty(ip)) return;

                if (!string.IsNullOrEmpty(userId))
                {
                    using var cmd = connection.CreateCommand();
                    cmd.CommandText = "EXEC sp_set_session_context @key, @value, @read_only = 0;";
                    var pKey = cmd.CreateParameter(); pKey.ParameterName = "@key"; pKey.Value = "CurrentUserId";
                    var pVal = cmd.CreateParameter(); pVal.ParameterName = "@value"; pVal.Value = userId;
                    cmd.Parameters.Add(pKey); cmd.Parameters.Add(pVal);
                    await cmd.ExecuteNonQueryAsync(cancellationToken);
                }

                if (!string.IsNullOrEmpty(ip))
                {
                    using var cmd = connection.CreateCommand();
                    cmd.CommandText = "EXEC sp_set_session_context @key, @value, @read_only = 0;";
                    var pKey = cmd.CreateParameter(); pKey.ParameterName = "@key"; pKey.Value = "CurrentUserIp";
                    var pVal = cmd.CreateParameter(); pVal.ParameterName = "@value"; pVal.Value = ip;
                    cmd.Parameters.Add(pKey); cmd.Parameters.Add(pVal);
                    await cmd.ExecuteNonQueryAsync(cancellationToken);
                }
            }
            catch
            {
                // swallow errors
            }
        }

        public override void ConnectionOpened(DbConnection connection, ConnectionEndEventData eventData)
        {
            if (connection?.State == System.Data.ConnectionState.Open)
            {
                SetSessionContext(connection);
            }

            base.ConnectionOpened(connection, eventData);
        }

        public override async Task ConnectionOpenedAsync(DbConnection connection, ConnectionEndEventData eventData, CancellationToken cancellationToken = default)
        {
            if (connection?.State == System.Data.ConnectionState.Open)
            {
                await SetSessionContextAsync(connection, cancellationToken);
            }

            await base.ConnectionOpenedAsync(connection, eventData, cancellationToken);
        }
    }
}
