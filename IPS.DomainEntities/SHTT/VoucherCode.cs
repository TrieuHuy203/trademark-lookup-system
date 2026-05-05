using System;
using System.Collections.Generic;

namespace IPS.DomainEntities.SHTT;

public partial class VoucherCode
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public byte DiscountType { get; set; }

    public decimal DiscountValue { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public byte Status { get; set; }

    public int TotalQuantity { get; set; }

    public int UsedQuantity { get; set; }

    public DateTime? TimeCreated { get; set; }

    public string? PackageTypeJsonArray { get; set; }

    // Soft-delete flag: when true the record is considered deleted (kept in DB)
    public bool IsDeleted { get; set; }

    // Timestamp when the record was soft-deleted
    public DateTime? TimeDeleted { get; set; }
}
