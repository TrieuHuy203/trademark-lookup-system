using Microsoft.AspNetCore.Authorization;
using IPS.DomainEntities.Security;

namespace IPS.WebAdmin.Auth
{
    public class HasPermissionAttribute : AuthorizeAttribute
    {
        public HasPermissionAttribute(AppPermission permission) : base(policy: $"Permission:{permission.GetName()}") { }
    }
}
