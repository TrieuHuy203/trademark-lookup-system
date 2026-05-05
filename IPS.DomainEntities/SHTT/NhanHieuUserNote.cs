using System;
using System.Collections.Generic;

namespace IPS.DomainEntities.SHTT;

public partial class NhanHieuUserNote
{
    public int UserId { get; set; }

    public string NhanHieuSoDon { get; set; } = null!;

    public long AutoNumber { get; set; }

    public string? NoteTextJsonArray { get; set; }

    public DateTime TimeCreated { get; set; }

    public DateTime TimeUpdated { get; set; }

    public virtual UserIpss User { get; set; } = null!;
}
