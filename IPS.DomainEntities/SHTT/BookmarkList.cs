using System;
using System.Collections.Generic;

namespace IPS.DomainEntities.SHTT;

public partial class BookmarkList
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int UserId { get; set; }

    public DateTime TimeCreated { get; set; }

    public byte Status { get; set; }

    public byte Type { get; set; }

    public virtual ICollection<NhanhieuBookmark> NhanhieuBookmarks { get; set; } = new List<NhanhieuBookmark>();

    public virtual UserIpss User { get; set; } = null!;
}
