using Microsoft.AspNetCore.Mvc;
using IPS.DomainEntities;
using IPS.DomainEntities.SHTT;
using Microsoft.AspNetCore.Authorization;
using IPS.WebAdmin.AI;

namespace IPS.WebAdmin.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class VoucherAIController : ControllerBase
    {
        private readonly VoucherAIOrchestrator _aiOrchestrator;

        public VoucherAIController(ShttContext context)
        {
            _aiOrchestrator = new VoucherAIOrchestrator(context);
        }

        // API: Train model từ dữ liệu thực tế
        [HttpPost("train")]
        public IActionResult TrainModel()
        {
            try
            {
                _aiOrchestrator.TrainModelFromDatabase();
                return Ok(new { success = true, message = "AI voucher model trained successfully!" });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[VoucherAIController] TrainModel ERROR: {ex.Message}\n{ex.StackTrace}");
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        // API: Dự đoán điểm phù hợp voucher
        public class PredictVoucherRequest
        {
            public float? Budget { get; set; }
            public int? PackageId { get; set; }
            public string? FullName { get; set; }
            public string? Email { get; set; }
            public string? Phone { get; set; }
            public string? Company { get; set; }
        }

        [HttpPost("predict")]
        public ActionResult Predict([FromBody] PredictVoucherRequest input)
        {
            try
            {
                // Lấy thông tin gói và giá từ Orchestrator
                var packageObj = _aiOrchestrator.GetPackageById(input.PackageId);
                var priceObj = _aiOrchestrator.GetPackagePriceByPackageId(input.PackageId);
                if (packageObj == null || priceObj == null)
                    return Ok(new { success = false, message = "Không tìm thấy gói dịch vụ phù hợp." });

                var package = packageObj;
                var price = priceObj;
                float packagePrice = price.Price > 0 ? (float)price.Price : (input.Budget ?? 0);


                // Lấy danh sách voucher khả dụng cho gói qua orchestrator
                var vouchers = _aiOrchestrator.GetAvailableVouchersForPackage(package.Name);

                VoucherCode bestVoucher = null;
                float bestScore = float.MinValue;
                float bestFinalPrice = float.MaxValue;
                foreach (var voucher in vouchers)
                {
                    // Sửa logic: DiscountType=0 là %, DiscountType=1 là tiền mặt
                    float discount = voucher.DiscountType == 0
                        ? (packagePrice * (float)voucher.DiscountValue / 100f)
                        : (float)voucher.DiscountValue;
                    float finalPrice = packagePrice - discount;
                    if (finalPrice < 0) finalPrice = 0;
                    // Nếu ngân sách user >= giá sau giảm thì mới xét
                    if (input.Budget != null && finalPrice > input.Budget) continue;

                    // Mapping sang dữ liệu AI
                    var aiInput = new VoucherTrainingData
                    {
                        PackagePrice = packagePrice,
                        DiscountPercent = voucher.DiscountType == 0 ? (float)voucher.DiscountValue : 0,
                        DiscountAmount = voucher.DiscountType == 1 ? (float)voucher.DiscountValue : 0,
                        PackageTier = (float)package.Type,
                        VoucherType = voucher.DiscountType,
                        SavingsAmount = discount,
                        SavingsPercent = packagePrice > 0 ? discount / packagePrice * 100f : 0,
                        RelevanceScore = 0
                    };
                    var score = _aiOrchestrator.PredictVoucher(aiInput);
                    // Ưu tiên score cao nhất, nếu bằng thì chọn voucher giúp tiết kiệm nhiều nhất
                    if (score > bestScore || (score == bestScore && finalPrice < bestFinalPrice))
                    {
                        bestScore = score;
                        bestVoucher = voucher;
                        bestFinalPrice = finalPrice;
                    }
                }

                if (bestVoucher != null)
                {
                    return Ok(new
                    {
                        success = true,
                        voucherCode = bestVoucher.Code,
                        discountType = bestVoucher.DiscountType,
                        discountValue = bestVoucher.DiscountValue,
                        finalPrice = bestFinalPrice,
                        score = bestScore
                    });
                }
                else
                {
                    return Ok(new { success = false, message = "Không nhận được gợi ý voucher phù hợp." });
                }
            }
            catch (Exception ex)
            {
                // Log lỗi ra console để debug
                Console.WriteLine($"[VoucherAIController] Predict ERROR: {ex.Message}\n{ex.StackTrace}");
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
    }
}
