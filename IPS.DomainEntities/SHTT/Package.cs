using System;
using System.Collections.Generic;

namespace IPS.DomainEntities.SHTT
{
    public class Package
    {
        public int ID { get; set; }
        public string Name { get; set; } = null!;
        public string DescriptionJson { get; set; } = null!;
        public decimal Price { get; set; }
        public int DurationDays { get; set; }
        public byte Status { get; set; }
        public DateTime TimeCreated { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? HistoryLogs { get; set; }
        public byte Type { get; set; }
        public string ConfigsJson { get; set; } = null!;
        public short? Priority { get; set; }

        public ICollection<PackageFeature> PackageFeatures { get; set; } = new List<PackageFeature>();
        public ICollection<PackagePrice> PackagePrices { get; set; } = new List<PackagePrice>();
       
    }
}
