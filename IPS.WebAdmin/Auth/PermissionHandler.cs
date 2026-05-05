using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using IPS.BusinessService.Interfaces;
using Microsoft.Extensions.Logging;

namespace IPS.WebAdmin.Auth
{
    public class PermissionHandler : AuthorizationHandler<PermissionRequirement>
    {
        private readonly IPermissionService _permissionService;
        private readonly ILogger<PermissionHandler> _logger;
        public PermissionHandler(IPermissionService permissionService, ILogger<PermissionHandler> logger)
        {
            _permissionService = permissionService;
            _logger = logger;
        }

        protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
        {
            if (context.User?.Identity?.IsAuthenticated != true) return;

            var idClaim = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? context.User.FindFirst("sub")?.Value;
            if (!int.TryParse(idClaim, out var userId)) return;

            var has = false;
            try
            {
                has = await _permissionService.HasPermissionAsync(userId, requirement.PermissionName);
                if (has)
                {
                    context.Succeed(requirement);
                }
            }
            catch (System.Exception ex)
            {
                _logger?.LogError(ex, "Error checking permission for user {UserId} permission {Permission}", userId, requirement.PermissionName);
            }

            _logger?.LogInformation("Permission check: userId={UserId}, permission={Permission}, result={Result}", userId, requirement.PermissionName, has);
        }
    }
}
