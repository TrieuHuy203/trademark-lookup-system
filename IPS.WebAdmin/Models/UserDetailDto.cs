using System;

namespace IPS.WebAdmin.Models
{
    // [windsurf]: DTO chứa thông tin chi tiết người dùng để trả về từ API
    public class UserDetailDto
    {
        // [windsurf]: Thông tin cơ bản
        public int Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public decimal Balance { get; set; }
        public string? BalanceFormatted { get; set; }
        public bool IsVerifiedEmail { get; set; }
        
        
        // [windsurf]: Thông tin thời gian
        public DateTime TimeCreated { get; set; }
        public string? TimeCreatedFormatted { get; set; }
        public DateTime? TimeLastLogin { get; set; }
        public string? TimeLastLoginFormatted { get; set; }
        public DateTime? TimeLastChangePassword { get; set; }
        public string? TimeLastChangePasswordFormatted { get; set; }
        
        // [windsurf]: Thông tin giới hạn
        public int? DeviceLimit { get; set; }
        public int? LimitBookmarkList { get; set; }
        
        // [windsurf]: Danh sách role (nếu có)
        public System.Collections.Generic.List<IPS.WebAdmin.Models.RoleDto>? Roles { get; set; }
    }
}
