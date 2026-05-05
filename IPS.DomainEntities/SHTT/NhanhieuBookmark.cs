using System;
using System.Collections.Generic;

namespace IPS.DomainEntities.SHTT;

public partial class NhanhieuBookmark
{
    public int ListId { get; set; }

    public string SoDon { get; set; } = null!;

    public DateTime TimeCreated { get; set; }

    public virtual BookmarkList List { get; set; } = null!;
}
