using System;
using System.Collections.Generic;

namespace IPS.WebAdmin.Models
{
    public class PackageEditViewModel
    {
        public int ID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string DescriptionJson { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int DurationDays { get; set; }
        public byte Status { get; set; } = 1;
        public DateTime TimeCreated { get; set; } = DateTime.Now;
        public DateTime StartDate { get; set; } = DateTime.Now;
        public DateTime? EndDate { get; set; }
        public string? HistoryLogs { get; set; }
        public byte Type { get; set; }
        public string ConfigsJson { get; set; } = string.Empty;
        public short? Priority { get; set; }

        public List<PackageFeatureDto> Features { get; set; } = new List<PackageFeatureDto>();
        public List<PackagePriceDto> Prices { get; set; } = new List<PackagePriceDto>();
    }

    public class PackageFeatureDto
    {
        public int? Id { get; set; }
        public string FeatureKey { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public bool IsIncluded { get; set; } = true;
        public int? SortOrder { get; set; }
    }

    public class PackagePriceDto
    {
        public int? Id { get; set; }
        public decimal Price { get; set; }
        public string Currency { get; set; } = "VND";
        public string BillingPeriod { get; set; } = "monthly";
        public int? DurationDays { get; set; }
        public DateTime? EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
