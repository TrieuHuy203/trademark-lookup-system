using System;
using System.Collections.Generic;

namespace IPS.DomainEntities.SHTT;

public partial class TrademarkSearchLog
{
    public long Id { get; set; }

    public string SearchQuery { get; set; } = null!;

    public string Ip { get; set; } = null!;

    public string? UserAgent { get; set; }

    public DateTime TimeCreated { get; set; }

    public long MillisecondsResult { get; set; }

    public int SearchResultCount { get; set; }

    public int? LuceneDuration { get; set; }

    public int? UserIpsid { get; set; }

    public string? BrowserUniqueId { get; set; }

    public int? LuceneResultCount { get; set; }

    public string? Ipcountry { get; set; }
}
