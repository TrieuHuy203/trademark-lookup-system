using System;

namespace IPS.WebAdmin.DTOs
{
    // [windsurf]: DTO chứa thông tin chi tiết của bookmark nhãn hiệu
    public class NhanhieuBookmarkDTO
    {
        // [windsurf]: ID của bookmark list
        public int ListId { get; set; }
        
        // [windsurf]: Số đơn nhãn hiệu
        public string SoDon { get; set; } = string.Empty;
        
        // [windsurf]: Ngày tạo bookmark
        public DateTime TimeCreated { get; set; }
        
        // [windsurf]: Tên của bookmark list
        public string ListName { get; set; } = string.Empty;
        
        // [windsurf]: Người tạo bookmark list
        public string CreatedBy { get; set; } = string.Empty;
        
        // [windsurf]: Thông tin về nhãn hiệu (nếu có)
        public string TenNhanHieu { get; set; } = string.Empty;
        
        // [windsurf]: Ngày nộp đơn (nếu có)
        public DateTime? NgayNop { get; set; }
    }
}
