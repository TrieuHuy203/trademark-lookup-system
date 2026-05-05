using System;
using System.Collections.Generic;

namespace IPS.DomainEntities.SHTT;

public partial class UserTransaction
{
    public long Id { get; set; }

    public int UserId { get; set; }

    public DateTime TimeCreated { get; set; }

    public decimal Amount { get; set; }

    public decimal AmountBefore { get; set; }

    public decimal AmountAfter { get; set; }

    public byte Type { get; set; }

    public long RefId { get; set; }

    public string? ExtraData { get; set; }

    public virtual UserIpss User { get; set; } = null!;
}
