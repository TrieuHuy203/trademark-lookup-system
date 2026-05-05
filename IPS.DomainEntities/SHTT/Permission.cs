using System;
using System.Collections.Generic;

namespace IPS.DomainEntities.SHTT
{
    public class Permission
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? DisplayName { get; set; } // tên hiển thị
        public string? Description { get; set; } //  mô tả
        public bool IsActive { get; set; } = true; // trạng thái kích hoạt
        public DateTime CreatedAt { get; set; } // thời gian tạo
        public DateTime? UpdatedAt { get; set; } // thời gian cập nhật cuối cùng

        public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
        public ICollection<UserPermission> UserPermissions { get; set; } = new List<UserPermission>();
    }
}
