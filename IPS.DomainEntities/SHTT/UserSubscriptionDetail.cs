using System;
using System.Collections.Generic;

namespace IPS.DomainEntities.SHTT;

public partial class UserSubscriptionDetail
{
    public long UserSubscriptionId { get; set; }

    /// <summary>
    /// phan biet giua loai dang ky theo doi nhan hieu (ref vao NhanHieuTienTrinhNotifications.AutoNumber) vs dang ky goi thanh vien (UserSubscriptions.PackageID)
    /// </summary>
    public long RefId { get; set; }

    public short Quantity { get; set; }

    public decimal Price { get; set; }

    public string? NhanHieuSoDon { get; set; }

    public long AutoNumber { get; set; }

    public virtual UserSubscription UserSubscription { get; set; } = null!;
}
