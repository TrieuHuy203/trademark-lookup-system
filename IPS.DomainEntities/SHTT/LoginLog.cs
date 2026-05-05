using System;
using System.Collections.Generic;

namespace IPS.DomainEntities.SHTT;

public partial class LoginLog
{
    public long Id { get; set; }

    public int UserIpid { get; set; }

    public DateTime TimeCreated { get; set; }

    public string Ip { get; set; } = null!;

    public byte Source { get; set; }

    public string UserAgent { get; set; } = null!;

    public byte DeviceType { get; set; }

    public string? BrowserUniqueId { get; set; }

    public string? Ipcountry { get; set; }
}
