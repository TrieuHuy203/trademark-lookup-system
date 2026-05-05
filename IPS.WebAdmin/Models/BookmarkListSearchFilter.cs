using IPS.WebAdmin.Models;

namespace IPS.WebAdmin.Models
{
  public class BookmarkListSearchFilter : SearchFilter
  {
    // cursor: ID của danh sách bookmark
    public int? ID { get; set; }
    
    // cursor: Tên danh sách bookmark
    public string Name { get; set; }
    
    // cursor: ID của người dùng sở hữu danh sách
    public int? UserId { get; set; }
    
    // cursor: Thời gian tạo từ
    public DateTime? DateFrom { get; set; }
    
    // cursor: Thời gian tạo đến
    public DateTime? DateTo { get; set; }
    
    // cursor: Trạng thái danh sách
    public byte? Status { get; set; }
    
    // cursor: Loại danh sách
    public byte? Type { get; set; }
  }
} 