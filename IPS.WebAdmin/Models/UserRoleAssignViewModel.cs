using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using IPS.DomainEntities.SHTT;

namespace IPS.WebAdmin.Models
{
    public class UserRoleAssignViewModel
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        public int RoleId { get; set; }

        // Roles are supplied only for the GET that renders the form. Make nullable
        // so POST model-binding won't treat it as implicitly required.
        public IEnumerable<Role>? Roles { get; set; }

        // When editing, this holds the original role id so we can replace it.
        public int? OriginalRoleId { get; set; }
        // Display name for the user (for showing in the modal). Populated by controller.
        public string? UserDisplayName { get; set; }
    }
}
