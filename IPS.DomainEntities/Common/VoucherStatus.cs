using System;

namespace IPS.DomainEntities.Common
{
    /// <summary>
    /// Voucher status values stored in DB as byte.
    /// Keep explicit values to match DB data.
    /// This file is intentionally placed under IPS.DomainEntities.Common so SHTT folder is not modified.
    /// </summary>
    public enum VoucherStatus : byte
    {
        Inactive = 0,
        Active = 1, // đang hoạt động
        Expired = 2, 
        UsedOut = 3
    }
}
