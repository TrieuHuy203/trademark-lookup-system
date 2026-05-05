using System;

namespace IPS.WebAdmin.Models
{
    public class UserSubscriptionSummarySearchFilter : SearchFilter
    {        
        public int? UserId { get; set; }
        public int? PackageId { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }

        
    }
}
