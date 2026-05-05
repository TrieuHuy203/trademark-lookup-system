using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using IPS.DomainEntities.SHTT;

namespace IPS.WebAdmin.Models
{
    public class UserPermissionEditViewModel
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        public int OriginalPermissionId { get; set; }

        [Required]
        public int PermissionId { get; set; }

        public IEnumerable<Permission>? Permissions { get; set; }

        public bool IsAllowed { get; set; }

        public DateTime AssignedAt { get; set; }

        public int? AssignedBy { get; set; }
    }
}
