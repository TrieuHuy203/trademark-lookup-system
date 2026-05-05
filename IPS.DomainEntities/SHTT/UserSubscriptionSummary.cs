using System;
using System.Collections.Generic;

namespace IPS.DomainEntities.SHTT;

public partial class UserSubscriptionSummary
{
    public int UserId { get; set; }

    public int PackageId { get; set; }

    public DateTime EndDate { get; set; }

    public byte NumberOfSharedUsers { get; set; }

    public DateTime TimeCreated { get; set; }

    public DateTime TimeUpdated { get; set; }

    public virtual UserIpss User { get; set; } = null!;
}
