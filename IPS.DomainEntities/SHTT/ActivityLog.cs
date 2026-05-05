using System;
using System.Collections.Generic;

namespace IPS.DomainEntities.SHTT;

public partial class ActivityLog
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Key1 { get; set; }

    public string? Key2 { get; set; }

    public string? Key3 { get; set; }

    public string? Key4 { get; set; }

    public string? Key5 { get; set; }

    public DateTime TimeCreated { get; set; }

    public int? UserIpsid { get; set; }

    public string? BrowseUniqueId { get; set; }

    public string? Key6 { get; set; }

    public string? Key7 { get; set; }

    public string? Ip { get; set; }

    public string? UserAgent { get; set; }

    public string? WebSessionId { get; set; }

    public string? PageTitle { get; set; }

    public string? Referer { get; set; }

    public string? QueryString { get; set; }

    public string? Ipcountry { get; set; }
}
