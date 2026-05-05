using System;

namespace IPS.WebAdmin.DTOs
{
    // [windsurf]: DTO chứa thông tin chi tiết của tóm tắt đăng ký gói người dùng
    public class UserSubscriptionSummaryDTO
    {
        // [windsurf]: ID người dùng
        public int UserId { get; set; }
        
        // [windsurf]: Email người dùng (nếu có)
        public string UserEmail { get; set; } = string.Empty;
        
        // [windsurf]: Tên người dùng (nếu có)
        public string UserFullName { get; set; } = string.Empty;
        
        // [windsurf]: ID gói dịch vụ
        public int PackageId { get; set; }
        
        // [windsurf]: Tên gói dịch vụ (nếu có thông tin)
        public string PackageName { get; set; } = string.Empty;
        
        // [windsurf]: Ngày kết thúc gói
        public DateTime EndDate { get; set; }
        
        // [windsurf]: Số lượng người dùng được chia sẻ
        public byte NumberOfSharedUsers { get; set; }
        
        // [windsurf]: Thời gian tạo
        public DateTime TimeCreated { get; set; }
        
        // [windsurf]: Thời gian cập nhật
        public DateTime TimeUpdated { get; set; }
    }
}
