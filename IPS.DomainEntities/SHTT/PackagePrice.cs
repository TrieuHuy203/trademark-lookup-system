using System;

namespace IPS.DomainEntities.SHTT
{
    public class PackagePrice
    {
        public int Id { get; set; }
        public int PackageId { get; set; }
        public decimal Price { get; set; }
        public string Currency { get; set; } = "VND";
        public string BillingPeriod { get; set; } = null!;
        public int? DurationDays { get; set; }
        public DateTime? EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
        public bool IsActive { get; set; } = true;

        public Package? Package { get; set; }
    }
}
