using System;
using System.Collections.Generic;

namespace IPS.DomainEntities.SHTT;

public partial class UserSubscription
{
    public long Id { get; set; }

    public Guid Guid { get; set; }

    public int UserId { get; set; }

    public byte Type { get; set; }

    public int PackageId { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public DateTime TimeCreated { get; set; }

    public string? HistoryLogs { get; set; }

    public DateTime? TimeCancelled { get; set; }

    public decimal? DiscountAmount { get; set; }

    public decimal TotalAmount { get; set; }

    public byte Status { get; set; }

    public DateTime? TimeActived { get; set; }

    public string? PaymentRefId { get; set; }

    public DateTime? TimePayment { get; set; }

    public int? VoucherCodeId { get; set; }

    public decimal? VoucherDiscountAmount { get; set; }

    public decimal TotalAmountOriginal { get; set; }

    public DateTime? TimeCreateNotificationPaid { get; set; }

    public byte NumberOfSharedUsers { get; set; }

    public DateTime? TimeTrackFbPixel { get; set; }

    public virtual UserIpss User { get; set; } = null!;

    public virtual ICollection<UserSubscriptionDetail> UserSubscriptionDetails { get; set; } = new List<UserSubscriptionDetail>();
}
