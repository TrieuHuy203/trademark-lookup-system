using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using IPS.DomainEntities.SHTT;

namespace IPS.WebAdmin.Models
{
    public class RolePermissionAssignViewModel
    {
        [Required]
        public int RoleId { get; set; }

        // allow selecting multiple permissions
        [Required]
        public IEnumerable<int>? PermissionIds { get; set; }

        public IEnumerable<Role>? Roles { get; set; }

        public IEnumerable<Permission>? Permissions { get; set; }
    }
}
