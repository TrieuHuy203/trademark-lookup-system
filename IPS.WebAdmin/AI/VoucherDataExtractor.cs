using System.Collections.Generic;
using System.Linq;
using IPS.DomainEntities;
using IPS.DomainEntities.SHTT;
using IPS.DomainEntities;
using IPS.DomainEntities.Common;

namespace IPS.WebAdmin.AI
{
    public class VoucherDataExtractor
    {
        private readonly ShttContext _context;
        public VoucherDataExtractor(ShttContext context)
        {
            _context = context;
        }

        // Lấy dữ liệu training từ database (ví dụ đơn giản)
        public List<VoucherTrainingData> GetTrainingData()
        {
            // Join các bảng cần thiết, ví dụ: UserSubscriptions, Packages, PackagePrices, VoucherCodes
            var query = from us in _context.UserSubscriptions
                        join p in _context.Packages on us.PackageId equals p.ID
                        join pp in _context.PackagePrices on p.ID equals pp.PackageId
                        join v in _context.VoucherCodes on us.VoucherCodeId equals v.Id into voucherJoin
                        from v in voucherJoin.DefaultIfEmpty()
                        where us.VoucherCodeId != null && v != null
                        && pp.Price > 0
                        && (v.DiscountType != 1 || v.DiscountValue > 0)
                        select new VoucherTrainingData
                        {
                            PackagePrice = (float)(pp.Price),
                            DiscountPercent = (float)(v.DiscountType == 0 ? v.DiscountValue : (pp.Price > 0 ? (v.DiscountValue / pp.Price) * 100 : 0)),
                            DiscountAmount = (float)(v.DiscountType == 1 ? v.DiscountValue : (pp.Price * v.DiscountValue / 100)),
                            PackageTier = (float)(p.Type),
                            VoucherType = (float)(v.DiscountType),
                            SavingsAmount = (float)(us.VoucherDiscountAmount ?? 0),
                            SavingsPercent = (float)((us.VoucherDiscountAmount ?? 0) / (pp.Price > 0 ? pp.Price : 1) * 100),
                            RelevanceScore = 100 // Gán 100 cho các trường hợp user đã dùng voucher này (có thể điều chỉnh)
                        };
            // Lấy dữ liệu từ DB trước, sau đó lọc trên bộ nhớ để tránh lỗi dịch LINQ
            var list = query.ToList();
            var filtered = list.Where(x => x.PackagePrice > 0 && x.DiscountAmount >= 0 && x.SavingsPercent >= 0 && !float.IsInfinity(x.SavingsPercent) && !float.IsNaN(x.SavingsPercent)).ToList();
            return filtered;
        }
    }
}
