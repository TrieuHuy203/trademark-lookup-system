using System;

namespace IPS.DomainEntities.SHTT;

/// <summary>
/// Lưu logs các hành động quản trị: tạo/sửa/xóa User, Voucher, Package, phân quyền...
/// </summary>
public partial class AdminActivityLog
{
    /// <summary>
    /// ID tự tăng
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// ID của admin thực hiện hành động (FK to UserIPSs.ID)
    /// </summary>
    public int? AdminUserId { get; set; }

    /// <summary>
    /// Loại hành động: "Create", "Update", "Delete"
    /// </summary>
    public string Action { get; set; } = null!;

    /// <summary>
    /// Tên entity: "UserIPSs", "VoucherCodes", "Packages", "UserRoles"...
    /// </summary>
    public string EntityName { get; set; } = null!;

    /// <summary>
    /// ID của entity bị thay đổi
    /// </summary>
    public int? EntityId { get; set; }

    /// <summary>
    /// Giá trị cũ (JSON format)
    /// </summary>
    public string? OldValues { get; set; }

    /// <summary>
    /// Giá trị mới (JSON format)
    /// </summary>
    public string? NewValues { get; set; }

    /// <summary>
    /// Mô tả chi tiết (optional)
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// IP address của admin
    /// </summary>
    public string? IpAddress { get; set; }

    /// <summary>
    /// Thời gian thực hiện
    /// </summary>
    public DateTime TimeCreated { get; set; }
}
