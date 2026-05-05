using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using IPS.WebAdmin.Extensions;
using IPS.BusinessService.Interfaces;
using System.Security.Claims;
using Microsoft.Extensions.DependencyInjection;

namespace IPS.WebAdmin.TagHelpers
{
    // Usage in Razor view:
    // <div has-permission="Permission.Name"> ... </div>
    [HtmlTargetElement(Attributes = "has-permission")]
    public class HasPermissionTagHelper : TagHelper
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public HasPermissionTagHelper(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        [HtmlAttributeName("has-permission")]
        public string Permission { get; set; } = string.Empty;

        // Mode: "hide" (default) will remove element entirely when no permission.
        // "disable" will keep the element but disable it and show an alert on click (if no existing onclick).
        [HtmlAttributeName("has-permission-mode")]
        public string Mode { get; set; } = "hide";

        public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var has = user != null && !string.IsNullOrWhiteSpace(Permission) && user.HasPermission(Permission);

            // If claim-based check didn't indicate permission, consult DB (UserPermission override or RolePermission)
            if (!has && user != null && !string.IsNullOrWhiteSpace(Permission))
            {
                try
                {
                    var svc = _httpContextAccessor.HttpContext?.RequestServices.GetService(typeof(IPermissionService)) as IPermissionService;
                    if (svc != null)
                    {
                        var idClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? user.FindFirst("sub")?.Value;
                        if (int.TryParse(idClaim, out var userId))
                        {
                            var dbHas = await svc.HasPermissionAsync(userId, Permission);
                            if (dbHas) has = true;
                        }
                    }
                }
                catch
                {
                    // If DB check fails, fall back to claim-only behavior (do not grant permission).
                }
            }
            if (!has)
            {
                if (string.Equals(Mode, "disable", System.StringComparison.OrdinalIgnoreCase))
                {
                    // Keep element but make it non-interactive where possible
                    // Add disabled attribute for form controls
                    output.Attributes.SetAttribute("disabled", "disabled");

                    // Add a title attribute to explain why
                    var titleAttr = output.Attributes.FirstOrDefault(a => string.Equals(a.Name, "title", System.StringComparison.OrdinalIgnoreCase));
                    if (titleAttr == null)
                    {
                        output.Attributes.SetAttribute("title", "Bạn không có quyền thực hiện hành động này.");
                    }

                    // If no onclick exists, add a simple alert to inform user and prevent action
                    var onclick = output.Attributes.FirstOrDefault(a => string.Equals(a.Name, "onclick", System.StringComparison.OrdinalIgnoreCase));
                    if (onclick == null)
                    {
                        output.Attributes.SetAttribute("onclick", "alert('Bạn không có quyền thực hiện hành động này.'); return false;");
                    }

                    // Add a CSS class for disabled appearance if not present
                    var classAttr = output.Attributes.FirstOrDefault(a => string.Equals(a.Name, "class", System.StringComparison.OrdinalIgnoreCase));
                    var existingClass = classAttr?.Value?.ToString() ?? string.Empty;
                    if (!existingClass.Contains("permission-disabled"))
                    {
                        var newClass = (existingClass + " permission-disabled").Trim();
                        output.Attributes.SetAttribute("class", newClass);
                    }

                    return;
                }

                // Default: hide element entirely
                output.SuppressOutput();
                return;
            }

            await base.ProcessAsync(context, output);
        }
    }
}
