using IPS.DomainEntities.SHTT;

namespace IPS.WebAdmin.Models
{
    public class UserRoleDetailViewModel
    {
        public int UserId { get; set; }
        public string? UserDisplayName { get; set; }
        public string? UserEmail { get; set; }

        public int RoleId { get; set; }
        public string? RoleName { get; set; }
        public string? RoleDisplayName { get; set; }
        public string? RoleDescription { get; set; }

        public System.DateTime AssignedAt { get; set; }
        public int? AssignedBy { get; set; }
    }
}