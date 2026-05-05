using System.Security.Claims;
using System.Linq;

namespace IPS.WebAdmin.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        // Kiểm tra xem user có claim permission cụ thể hay không.
        // Trước hết kiểm tra claim "permission" (đã được đính khi sign-in),
        // nếu không có, có thể fallback sang kiểm tra role (User.IsInRole)
        public static bool HasPermission(this ClaimsPrincipal user, string permissionName)
        {
            if (user == null) return false;
            if (string.IsNullOrWhiteSpace(permissionName)) return false;

            // Nếu user có claim permission (được đính khi sign-in), tôn trọng claim đó.
            // IMPORTANT: Không tự động cho role 'Admin' toàn quyền ở đây —
            // nếu muốn admin có tất cả quyền, hãy gán claim thích hợp hoặc xử lý ở AuthorizationHandler/Policy.
            var hasClaim = user.Claims.Any(c => string.Equals(c.Type, "permission", System.StringComparison.OrdinalIgnoreCase)
                                                && string.Equals(c.Value, permissionName, System.StringComparison.OrdinalIgnoreCase));
            return hasClaim;
        }
    }
}
