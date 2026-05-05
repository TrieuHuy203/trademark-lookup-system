using System;

namespace IPS.WebAdmin.Models
{
    /// <summary>
    /// Model chu1ee9a cu00e1c tiu00eau chu00ed tu00ecm kiu1ebfm cho u0111u0103ng ku00fd gu00f3i du1ecbch vu1ee5
    /// </summary>
    public class UserSubscriptionSearchFilter
    {
        /// <summary>
        /// ID u0111u0103ng ku00fd cu1ea7n tu00ecm
        /// </summary>
        public long? Id { get; set; }

        /// <summary>
        /// ID ngu01b0u1eddi du00f9ng cu1ea7n tu00ecm
        /// </summary>
        public int? UserId { get; set; }

        /// <summary>
        /// Lou1ea1i gu00f3i du1ecbch vu1ee5 cu1ea7n tu00ecm
        /// </summary>
        public byte? Type { get; set; }

        /// <summary>
        /// ID gu00f3i du1ecbch vu1ee5 cu1ea7n tu00ecm
        /// </summary>
        public int? PackageId { get; set; }

        /// <summary>
        /// Tru1ea1ng thu00e1i u0111u0103ng ku00fd cu1ea7n tu00ecm
        /// </summary>
        public byte? Status { get; set; }

        /// <summary>
        /// Ngu00e0y bu1eaft u0111u1ea7u tu1eeb
        /// </summary>
        public DateTime? StartDateFrom { get; set; }

        /// <summary>
        /// Ngu00e0y bu1eaft u0111u1ea7u u0111u1ebfn
        /// </summary>
        public DateTime? StartDateTo { get; set; }

        /// <summary>
        /// Ngu00e0y ku1ebft thu00fac tu1eeb
        /// </summary>
        public DateTime? EndDateFrom { get; set; }

        /// <summary>
        /// Ngu00e0y ku1ebft thu00fac u0111u1ebfn
        /// </summary>
        public DateTime? EndDateTo { get; set; }

        /// <summary>
        /// Chu1ec9 su1ed1 trang hiu1ec7n tu1ea1i
        /// </summary>
        public int PageIndex { get; set; } = 1;

        /// <summary>
        /// Su1ed1 lu01b0u1ee3ng bu1ea3n ghi tru00ean mu1ed9t trang
        /// </summary>
        public int PageSize { get; set; } = 10;
    }
}
