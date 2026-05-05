using System;

namespace IPS.DomainEntities.SHTT
{
    public class UserRole
    {
        public int UserId { get; set; }
        public int RoleId { get; set; }
        public DateTime AssignedAt { get; set; }
        public int? AssignedBy { get; set; }

          public Role Role { get; set; }
        public UserIpss User { get; set; } 
    }
}
