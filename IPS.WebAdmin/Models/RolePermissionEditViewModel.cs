using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using IPS.DomainEntities.SHTT;

namespace IPS.WebAdmin.Models
{
    public class RolePermissionEditViewModel
    {
        [Required]
        public int RoleId { get; set; }

        // original permission id (used to locate the existing composite-key entity)
        public int OriginalPermissionId { get; set; }

        // allow selecting multiple permissions (checkbox list)
        [Required]
        public IEnumerable<int>? PermissionIds { get; set; }

        public IEnumerable<Permission>? Permissions { get; set; }
    }
}
