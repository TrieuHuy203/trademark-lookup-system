using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using IPS.DomainEntities.SHTT;

namespace IPS.WebAdmin.Models
{
    public class UserPermissionAssignViewModel
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        public List<int>? PermissionIds { get; set; }

        public IEnumerable<Permission>? Permissions { get; set; }

        public bool IsAllowed { get; set; } = true;

        public string? UserDisplayName { get; set; }
        // Optional: who assigned these permissions (UserId)
        public int? AssignedBy { get; set; }
    }
}
