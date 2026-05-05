using System;

namespace IPS.WebAdmin.DTOs
{
    // [windsurf]: DTO chứa thông tin chi tiết của log tìm kiếm nhãn hiệu
    public class TrademarkSearchLogDTO
    {
        // [windsurf]: ID của log tìm kiếm
        public long Id { get; set; }
        
        // [windsurf]: Câu truy vấn tìm kiếm
        public string SearchQuery { get; set; } = string.Empty;
        
        // [windsurf]: Địa chỉ IP của người dùng
        public string Ip { get; set; } = string.Empty;
        
        // [windsurf]: User agent của trình duyệt
        public string? UserAgent { get; set; }
        
        // [windsurf]: Thời gian tạo log
        public DateTime TimeCreated { get; set; }
        
        // [windsurf]: Thời gian xử lý tìm kiếm (ms)
        public long MillisecondsResult { get; set; }
        
        // [windsurf]: Số kết quả tìm kiếm
        public int SearchResultCount { get; set; }
        
        // [windsurf]: Thời gian xử lý Lucene (ms)
        public int? LuceneDuration { get; set; }
        
        // [windsurf]: ID người dùng trong hệ thống
        public int? UserIpsid { get; set; }
        
        // [windsurf]: ID định danh trình duyệt
        public string? BrowserUniqueId { get; set; }
        
        // [windsurf]: Số kết quả từ Lucene
        public int? LuceneResultCount { get; set; }
        
        // [windsurf]: Quốc gia của IP
        public string? Ipcountry { get; set; }
    }
}
