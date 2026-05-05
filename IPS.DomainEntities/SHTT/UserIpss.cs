using System;
using System.Collections.Generic;

namespace IPS.DomainEntities.SHTT;

public partial class UserIpss
{
    public int Id { get; set; }

    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;

    public DateTime TimeCreated { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public int? LimitBookmarkList { get; set; }

    public int? LimitNhanHieusInBookmarkList { get; set; }

    public int? LimitNhanHieuTienTrinhNotification { get; set; }

    public string? BrowerUniqueIdFromRegister { get; set; }

    public bool IsVerifiedEmail { get; set; }

    public DateTime? TimeLastSendVerifyEmail { get; set; }

    public DateTime? TimeVerifiedEmail { get; set; }

    public DateTime? TimeLastLogin { get; set; }

    public decimal Balance { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime? TimeDeleted { get; set; }

    public DateTime? TimeLastSendResetPasswordEmail { get; set; }

    public DateTime? TimeLastVerifyResetPasswordFromEmail { get; set; }

    public DateTime? TimeLastChangePassword { get; set; }

    public DateTime? TimeRegistrationNhanHieuTienTrinhNotification { get; set; }

    public string? LogoCompanyPhoto { get; set; }

    public short? DeviceLimit { get; set; }

    public DateTime? TimeFirstUploadPhoto { get; set; }

    public DateTime? TimeFirstBookmark { get; set; }

    public DateTime? TimeFirstCreateNhanHieuNotification { get; set; }

    public DateTime? TimeLastCheckSummaryOneMonthForNhanHieuNotification { get; set; }

    public DateTime? TimeLastReadNotificationList { get; set; }

    public string? RegisterGasource { get; set; }

    public string? RegisterGacontent { get; set; }

    public string? RegisterGamedium { get; set; }

    public string? RegisterGacampaign { get; set; }

    public string? RegisterGaterm { get; set; }

    public string? RegisterRef { get; set; }

    public virtual ICollection<BookmarkList> BookmarkLists { get; set; } = new List<BookmarkList>();

    public virtual ICollection<NhanHieuUserNote> NhanHieuUserNotes { get; set; } = new List<NhanHieuUserNote>();

    public virtual ICollection<UserSubscriptionSummary> UserSubscriptionSummaries { get; set; } = new List<UserSubscriptionSummary>();

    public virtual ICollection<UserSubscription> UserSubscriptions { get; set; } = new List<UserSubscription>();

    public virtual ICollection<UserTransaction> UserTransactions { get; set; } = new List<UserTransaction>();

  
}
