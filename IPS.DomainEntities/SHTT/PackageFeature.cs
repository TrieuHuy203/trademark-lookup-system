using System;

namespace IPS.DomainEntities.SHTT
{
    public class PackageFeature
    {
        public int Id { get; set; }
        public int PackageId { get; set; }
        public string FeatureKey { get; set; } = null!;
        public string Title { get; set; } = null!;
        public bool IsIncluded { get; set; } = true;
        public int? SortOrder { get; set; }

        public Package? Package { get; set; }
    }
}
