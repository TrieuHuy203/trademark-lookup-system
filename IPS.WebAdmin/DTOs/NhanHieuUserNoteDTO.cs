using System;

namespace IPS.WebAdmin.DTOs
{
    // [windsurf]: DTO chứa thông tin chi tiết của ghi chú người dùng về nhãn hiệu
    public class NhanHieuUserNoteDTO
    {
        // [windsurf]: ID người dùng
        public int UserId { get; set; }
        
        // [windsurf]: Email người dùng (nếu có)
        public string UserEmail { get; set; } = string.Empty;
        
        // [windsurf]: Tên người dùng (nếu có)
        public string UserFullName { get; set; } = string.Empty;
        
        // [windsurf]: Số đơn nhãn hiệu
        public string NhanHieuSoDon { get; set; } = string.Empty;
        
        // [windsurf]: Số tự tăng
        public long AutoNumber { get; set; }
        
        // [windsurf]: Nội dung ghi chú dạng JSON Array
        public string NoteTextJsonArray { get; set; } = string.Empty;
        
        // [windsurf]: Thời gian tạo
        public DateTime TimeCreated { get; set; }
        
        // [windsurf]: Thời gian cập nhật
        public DateTime TimeUpdated { get; set; }
    }
}
