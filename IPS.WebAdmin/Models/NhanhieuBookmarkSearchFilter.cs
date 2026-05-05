using IPS.DomainEntities.Common;
using System;

namespace IPS.WebAdmin.Models
{
  // // [windsurf]: Filter tìm kiếm cho NhanhieuBookmark, kế thừa từ lớp SearchFilter cơ sở
  public class NhanhieuBookmarkSearchFilter : SearchFilter
  {
    // // [windsurf]: ID của bookmark list
    public int? ListId { get; set; }
    
    // // [windsurf]: Số đơn nhãn hiệu
    public string SoDon { get; set; }
    
    // // [windsurf]: Ngày tạo từ
    public DateTime? DateFrom { get; set; }
    
    // // [windsurf]: Ngày tạo đến 
    public DateTime? DateTo { get; set; }
  }
}
