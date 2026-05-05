// Package-level search quota configuration
using System;
using System.Collections.Generic;

namespace IPS.DomainEntities.SHTT;

public partial class PackageSearchQuota
{
    // Primary key: references Packages.ID
    public int PackageId { get; set; }

    // Maximum number of searches allowed per period (e.g., per day). NULL = unlimited
    public int? LimitPerDay { get; set; }

    // Period window in days (e.g., 1 = daily, 30 = monthly). NULL = unspecified
    public int? PeriodDays { get; set; }

    // Optional expiration for this quota configuration
    public DateTime? ExpiresAt { get; set; }

    // Whether this package quota is active
    public bool IsActive { get; set; } = true;

    // Navigation property (optional)
    public virtual Package? Package { get; set; }
}
