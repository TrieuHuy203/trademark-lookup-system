using System;

namespace IPS.DomainEntities.SHTT
{
    public class UserPermission
    {
        public int UserId { get; set; }
        public int PermissionId { get; set; }
        public bool IsAllowed { get; set; }
        public DateTime AssignedAt { get; set; }
        public int? AssignedBy { get; set; }

        public Permission Permission { get; set; }
        // public UserIpss User { get; set; } // optional navigation
    }
}
