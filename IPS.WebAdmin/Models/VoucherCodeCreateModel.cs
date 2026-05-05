using System;

namespace IPS.WebAdmin.Models
{
    public class VoucherCodeCreateModel
    {
        public string Code { get; set; } = string.Empty;
        public byte DiscountType { get; set; } = 1; // 1 = %, 2 = amount
        public decimal DiscountValue { get; set; }
        public DateTime StartDate { get; set; } = DateTime.Today;
        public DateTime EndDate { get; set; } = DateTime.Today.AddMonths(1);
        public int TotalQuantity { get; set; } = 1;
        public byte Status { get; set; } = 1;
        public string? PackageTypeJsonArray { get; set; }
    }
}
