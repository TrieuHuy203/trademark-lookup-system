using System;

namespace IPS.WebAdmin.DTOs
{
    // [windsurf]: DTO chứa thông tin chi tiết của danh sách bookmark
    public class BookmarkListDTO
    {
        // [windsurf]: ID của danh sách bookmark
        public int Id { get; set; }
        
        // [windsurf]: Tên danh sách bookmark
        public string Name { get; set; } = string.Empty;
        
        // [windsurf]: ID người dùng tạo danh sách
        public int UserId { get; set; }
        
        // [windsurf]: Email người dùng tạo danh sách (nếu có)
        public string UserEmail { get; set; } = string.Empty;
        
        // [windsurf]: Thời gian tạo danh sách
        public DateTime TimeCreated { get; set; }
        
        // [windsurf]: Trạng thái của danh sách
        public byte Status { get; set; }
        
        // [windsurf]: Loại danh sách
        public byte Type { get; set; }
        
        // [windsurf]: Số lượng bookmark nhãn hiệu trong danh sách
        public int BookmarkCount { get; set; }
    }
}
