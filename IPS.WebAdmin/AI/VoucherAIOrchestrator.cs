
using System.Collections.Generic;
using IPS.DomainEntities;
using IPS.DomainEntities.SHTT;

namespace IPS.WebAdmin.AI
{
    public class VoucherAIOrchestrator
    {
        private readonly ShttContext _context;
        private readonly MLVoucherService _mlService;
        private readonly VoucherDataExtractor _extractor;

        public VoucherAIOrchestrator(ShttContext context)
        {
            _context = context;
            _mlService = new MLVoucherService();
            _extractor = new VoucherDataExtractor(_context);
        }

        // Lấy danh sách voucher khả dụng cho gói
        public List<VoucherCode> GetAvailableVouchersForPackage(string packageName)
        {
            var now = DateTime.Now;
            return _context.VoucherCodes
                .Where(v =>
                    (v.PackageTypeJsonArray == null || v.PackageTypeJsonArray.Contains(packageName))
                    && v.StartDate <= now && v.EndDate >= now
                    && v.Status == 1
                    && (v.IsDeleted == false || v.IsDeleted == null)
                    && v.TotalQuantity > v.UsedQuantity
                )
                .ToList();
        }

        // Public methods to get Package and PackagePrice by PackageId
        public Package? GetPackageById(int? packageId)
        {
            if (packageId == null) return null;
            return _context.Packages.FirstOrDefault(p => p.ID == packageId);
        }

        public PackagePrice? GetPackagePriceByPackageId(int? packageId)
        {
            if (packageId == null) return null;
            return _context.PackagePrices.FirstOrDefault(pp => pp.PackageId == packageId);
        }

        // Train model từ dữ liệu thực tế
        public void TrainModelFromDatabase()
        {
            List<VoucherTrainingData> data = _extractor.GetTrainingData();
            _mlService.TrainModel(data);
        }

        // Dự đoán điểm phù hợp voucher cho 1 trường hợp cụ thể
        public float PredictVoucher(VoucherTrainingData input)
        {
            return _mlService.Predict(input);
        }
    }
}
