using System;

namespace IPS.DomainEntities.SHTT
{
    public class RolePermission
    {
        public int RoleId { get; set; }
        public Role? Role { get; set; }

        public int PermissionId { get; set; }
        public Permission? Permission { get; set; }

        // Audit fields
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

       
// ID của người dùng đã gán quyền này cho vai trò
        public int? AssignedBy { get; set; }

       
// Điều hướng tùy chọn cho người dùng đã gán (nếu được cấu hình trong ánh xạ EF)
        public UserIpss? AssignedByUser { get; set; }
    }
}
