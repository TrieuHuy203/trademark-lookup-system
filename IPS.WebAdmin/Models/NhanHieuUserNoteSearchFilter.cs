using IPS.DomainEntities.Common;
using System;

namespace IPS.WebAdmin.Models
{
  /// <summary>
  /// // cursor: Model cho bộ lọc tìm kiếm ghi chú người dùng về nhãn hiệu
  /// </summary>
  public class NhanHieuUserNoteSearchFilter : SearchFilter
  {
    /// <summary>
    /// // cursor: ID người dùng
    /// </summary>
    public int? UserId { get; set; }

    /// <summary>
    /// // cursor: Số đơn nhãn hiệu
    /// </summary>
    public string? NhanHieuSoDon { get; set; }

    /// <summary>
    /// // cursor: Số tự tăng
    /// </summary>
    public long? AutoNumber { get; set; }

    /// <summary>
    /// // cursor: Ngày tạo từ
    /// </summary>
    public DateTime? DateFrom { get; set; }

    /// <summary>
    /// // cursor: Ngày tạo đến
    /// </summary>
    public DateTime? DateTo { get; set; }
  }
} 