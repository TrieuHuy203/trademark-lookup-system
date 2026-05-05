using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IPS.DomainEntities;

namespace IPS.WebAdmin.Controllers.Api
{
    [ApiController]
    [Route("api/chatbot")]
    public class ChatbotController : ControllerBase
    {
        private readonly ShttContext _context;
        private readonly IConfiguration _config;
        private readonly IHttpClientFactory _httpClientFactory;

        public ChatbotController(ShttContext context, IConfiguration config, IHttpClientFactory httpClientFactory)
        {
            _context = context;
            _config = config;
            _httpClientFactory = httpClientFactory;
        }

        // GET: /api/chatbot/pricing
        [HttpGet("pricing")]
        public async Task<IActionResult> GetPricing()
        {
            var now = DateTime.UtcNow;

            var packages = await _context.Packages
                .Where(p => p.Status == 1)
                .Include(p => p.PackagePrices)
                .OrderBy(p => p.Priority)
                .Select(p => new
                {
                    id = p.ID,
                    name = p.Name,
                    description = p.DescriptionJson,
                    // pick active price if any, else fallback to p.Price
                    price = p.PackagePrices
                        .Where(pp => pp.IsActive && (pp.EffectiveFrom == null || pp.EffectiveFrom <= now) && (pp.EffectiveTo == null || pp.EffectiveTo >= now))
                        .OrderBy(pp => pp.Id)
                        .Select(pp => new
                        {
                            amount = pp.Price,
                            currency = pp.Currency,
                            billingPeriod = pp.BillingPeriod,
                            durationDays = pp.DurationDays
                        })
                        .FirstOrDefault(),
                    fallbackPrice = new
                    {
                        amount = p.Price,
                        currency = "VND",
                        billingPeriod = "tháng",
                        durationDays = p.DurationDays
                    }
                })
                .ToListAsync();

            return Ok(new { packages });
        }

        // POST: /api/chatbot/ask - Using Google Gemini API
        [HttpPost("ask")]
        public async Task<IActionResult> AskChatGPT([FromBody] AskRequest request)
        {
            try
            {
                var apiKey = _config["Gemini:ApiKey"];
                var question = request?.Message?.Trim();
                if (string.IsNullOrEmpty(apiKey) || string.IsNullOrWhiteSpace(question))
                    return BadRequest(new { error = "API key or message not provided" });

              var cannedResponses = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
{
    // Chào hỏi
    {
        "Xin chào",
        "Chào bạn! 👋 Tôi là trợ lý SHTT, có thể giúp bạn tra cứu nhãn hiệu, xem phí tham khảo, quy trình và thời gian đăng ký."
    },
    {
        "Chào",
        "Chào bạn! 👋 Bạn muốn tra cứu nhãn hiệu hay tìm thông tin về đăng ký?"
    },

    // Tra cứu nhãn hiệu
    {
        "Cách tra cứu nhãn hiệu",
        "Bạn có thể tra cứu nhãn hiệu trên cổng trực tuyến của Cục SHTT hoặc WIPO. Nhập số đơn hoặc tên nhãn hiệu để tìm. Kết quả sẽ hiển thị trạng thái, ngày nộp và ngày hết hạn."
    },
    {
        "Tra cứu nhãn hiệu",
        "Để tra cứu nhãn hiệu, bạn vào cổng tra cứu của Cục SHTT (https://iplib.noip.gov.vn/) hoặc WIPO, nhập tên nhãn hiệu hoặc số đơn, sau đó kiểm tra trạng thái."
    },
    {
        "Cổng tra cứu",
        "Cổng tra cứu nhãn hiệu chính thức: https://iplib.noip.gov.vn/ hoặc WIPO Global Brand Database: https://www3.wipo.int/branddb/en/"
    },

    // Quy trình đăng ký
    {
        "Quy trình đăng ký",
        "Quy trình đăng ký nhãn hiệu gồm: (1) Tra cứu sơ bộ; (2) Nộp đơn đăng ký; (3) Thẩm định hình thức (~1 tháng); (4) Công bố đơn (~2 tháng); (5) Thẩm định nội dung (9-12 tháng); (6) Cấp văn bằng nếu đạt."
    },
    {
        "Đăng ký nhãn hiệu",
        "Đăng ký nhãn hiệu bao gồm các bước: Tra cứu, nộp đơn, thẩm định hình thức, công bố, thẩm định nội dung, cấp văn bằng. Thời gian tổng thể khoảng 12-14 tháng nếu không có tranh chấp."
    },
    {
        "Làm sao để đăng ký?",
        "Để đăng ký nhãn hiệu: (1) Tra cứu sơ bộ trên cổng SHTT; (2) Chuẩn bị hồ sơ và nộp đơn; (3) Chờ thẩm định hình thức (~1 tháng); (4) Công bố đơn (~2 tháng); (5) Thẩm định nội dung (9-12 tháng); (6) Nhận văn bằng nếu đạt."
    },

    // Chi phí
    {
        "Chi phí đăng ký",
        "Phí tham khảo: Lệ phí nộp đơn 150.000 VND/đơn; Phí thẩm định nội dung 550.000 VND/nhóm SPDV; Phí công bố đơn 120.000 VND/đơn; Phí tra cứu sơ bộ 500.000 VND/nhãn hiệu."
    },
    {
        "Phí đăng ký",
        "Bạn cần trả các loại phí: nộp đơn, thẩm định nội dung, công bố đơn và tra cứu sơ bộ. Chi tiết tham khảo trên cổng Cục SHTT."
    },
    {
        "Phí bao nhiêu?",
        "Phí tham khảo: Lệ phí nộp đơn 150.000 VND/đơn; Phí thẩm định nội dung 550.000 VND/nhóm SPDV; Phí công bố đơn 120.000 VND/đơn; Phí tra cứu sơ bộ 500.000 VND/nhãn hiệu."
    },
    {
        "Bao nhiêu tiền?",
        "Phí tham khảo: Lệ phí nộp đơn 150.000 VND/đơn; Phí thẩm định nội dung 550.000 VND/nhóm SPDV; Phí công bố đơn 120.000 VND/đơn; Phí tra cứu sơ bộ 500.000 VND/nhãn hiệu."
    },

    // Thời gian xử lý
    {
        "Thời gian xử lý",
        "Tra cứu sơ bộ 1-3 ngày; thẩm định hình thức ~1 tháng; công bố đơn ~2 tháng; thẩm định nội dung 9-12 tháng; cấp văn bằng nếu đạt."
    },
    {
        "Mất bao lâu?",
        "Toàn bộ quy trình đăng ký nhãn hiệu mất khoảng 12-14 tháng: Tra cứu sơ bộ 1-3 ngày, thẩm định hình thức ~1 tháng, công bố đơn ~2 tháng, thẩm định nội dung 9-12 tháng."
    },

    // Liên hệ hỗ trợ
    {
        "Liên hệ hỗ trợ",
        "Bạn có thể liên hệ email support@ips.local hoặc hotline 1900-xxxx (giờ hành chính)."
    },
    {
        "Hỗ trợ",
        "Để được hỗ trợ trực tiếp, liên hệ email support@ips.local hoặc hotline 1900-xxxx."
    },

    // Thông tin về nhãn hiệu
    {
        "Nhãn hiệu là gì",
        "Nhãn hiệu là dấu hiệu dùng để phân biệt hàng hóa/dịch vụ của doanh nghiệp này với doanh nghiệp khác. Bao gồm chữ, số, hình ảnh, logo, hoặc kết hợp."
    },
    {
        "Bảo hộ nhãn hiệu",
        "Nhãn hiệu được bảo hộ khi được Cục SHTT cấp văn bằng bảo hộ, có hiệu lực trên toàn quốc theo Luật SHTT."
    },
    {
        "Có cần tra cứu nhãn hiệu trước khi đăng ký không",
        "Có, tra cứu sơ bộ giúp tránh trùng lặp với nhãn hiệu đã đăng ký, giảm rủi ro bị từ chối."
    },
    {
        "Nhãn hiệu có bao lâu hết hạn?",
        "Nhãn hiệu được bảo hộ trong 10 năm kể từ ngày cấp văn bằng. Sau đó, bạn có thể gia hạn nhiều lần, mỗi lần 10 năm."
    },
    {
        "Nhãn hiệu của tôi được bảo hộ bao lâu?",
        "Nhãn hiệu được bảo hộ trong 10 năm kể từ ngày cấp. Bạn có thể gia hạn bảo hộ trước khi hết hạn, mỗi lần gia hạn là 10 năm."
    },

    // FAQ phổ biến
    {
        "Đơn bị từ chối",
        "Nếu đơn bị từ chối, bạn có thể nộp khiếu nại hoặc sửa đổi đơn theo hướng dẫn từ Cục SHTT."
    },
    {
        "Đơn từ chối vì lý do gì?",
        "Đơn có thể bị từ chối do: (1) Trùng lặp với nhãn hiệu đã đăng ký; (2) Không phân biệt được; (3) Vi phạm pháp luật; (4) Hồ sơ không đầy đủ. Bạn có thể khiếu nại theo quy định."
    },
    {
        "Có thể khiếu nại không?",
        "Có, nếu đơn bị từ chối, bạn có quyền nộp đơn khiếu nại tại Cục SHTT trong thời hạn quy định, kèm theo lý do và chứng cứ chứng minh."
    },
    {
        "Thời gian gia hạn nhãn hiệu",
        "Nhãn hiệu có hiệu lực 10 năm kể từ ngày cấp. Có thể gia hạn nhiều lần, mỗi lần 10 năm."
    },
    {
        "Đổi tên chủ sở hữu",
        "Bạn có thể nộp đơn thay đổi chủ sở hữu tại Cục SHTT, kèm theo giấy tờ chứng minh quyền sở hữu mới."
    },
    {
        "Tra cứu quốc tế",
        "Để tra cứu nhãn hiệu quốc tế, sử dụng WIPO Global Brand Database: https://www3.wipo.int/branddb/en/"
    },
    {
        "Có thể đăng ký nhãn hiệu nước ngoài không?",
        "Có, bạn có thể đăng ký nhãn hiệu quốc tế thông qua hệ thống Madrid của WIPO. Liên hệ Cục SHTT hoặc công ty tư vấn SHTT để được hướng dẫn."
    },
    {
        "Tranh chấp nhãn hiệu",
        "Nếu xảy ra tranh chấp, Cục SHTT sẽ hướng dẫn khiếu nại, đối thoại hoặc xử lý theo luật."
    },
    {
        "Hủy nhãn hiệu",
        "Nhãn hiệu có thể bị hủy nếu không sử dụng trong 5 năm hoặc vi phạm pháp luật về sở hữu trí tuệ."
    },
    {
        "Tìm nhãn hiệu giống",
        "Bạn có thể tra cứu sơ bộ để tìm nhãn hiệu giống hoặc tương tự trước khi nộp đơn."
    },
    {
        "Cần chuẩn bị gì để nộp đơn?",
        "Để nộp đơn đăng ký nhãn hiệu, bạn cần chuẩn bị: (1) Hình ảnh nhãn hiệu; (2) Danh sách hàng hóa/dịch vụ (theo phân loại Nice); (3) Giấy tờ pháp nhân (ĐKDN, GPĐK); (4) Lệ phí. Liên hệ Cục SHTT để biết chi tiết."
    },
    {
        "Cần phải có công ty/doanh nghiệp không để đăng ký?",
        "Không bắt buộc. Cá nhân, doanh nhân, công ty, tổ chức đều có thể đăng ký nhãn hiệu. Bạn chỉ cần chuẩn bị giấy tờ chứng minh danh tính và các tài liệu theo quy định."
    }
};


                if (cannedResponses.TryGetValue(question, out var cannedAnswer))
                    return Ok(new { answer = cannedAnswer, isCanned = true });

                // RAG: lấy tối đa 5 nhãn hiệu liên quan để làm ngữ cảnh
                var relatedMarks = await _context.NhanHieus
                    .Where(n =>
                        (n.SoDon != null && n.SoDon.Contains(question)) ||
                        (n.NhanHieuVi != null && n.NhanHieuVi.Contains(question)) ||
                        (n.NhanHieuEn != null && n.NhanHieuEn.Contains(question)))
                    .OrderByDescending(n => n.LastUpdated ?? n.NgayNopDon)
                    .Take(5)
                    .Select(n => new
                    {
                        n.SoDon,
                        n.NhanHieuVi,
                        n.TrangThai,
                        n.NgayHetHan,
                        n.NgayNopDon
                    })
                    .ToListAsync();

                var feeFallback = string.Join("\n", new[]
                {
                    "- Lệ phí nộp đơn: 150.000 VND/đơn (tham khảo)",
                    "- Phí thẩm định nội dung: 550.000 VND/nhóm SPDV (tham khảo)",
                    "- Phí công bố đơn: 120.000 VND/đơn (tham khảo)",
                    "- Phí tra cứu sơ bộ: 500.000 VND/nhãn hiệu (tham khảo)"
                });

                var faqFallback = string.Join("\n", new[]
                {
                    "- Liên hệ hỗ trợ: email support@ips.local hoặc hotline 1900-xxxx (tham khảo).",
                    "- Thời gian xử lý: tra cứu sơ bộ 1-3 ngày; thẩm định hình thức 1 tháng; công bố đơn ~2 tháng; thẩm định nội dung 9-12 tháng (tham khảo).",
                    "- Quy trình đăng ký: tra cứu → nộp đơn → thẩm định hình thức → công bố → thẩm định nội dung → cấp văn bằng (nếu đạt).",
                    "- Cách tra cứu nhãn hiệu: nhập số đơn hoặc tên nhãn hiệu; có thể tra cứu trên cổng trực tuyến Cục SHTT (WIPO/IPO)."
                });

                var contextText = relatedMarks.Any()
                    ? string.Join("\n", relatedMarks.Select(n =>
                        $"SoDon: {n.SoDon}; Ten: {n.NhanHieuVi}; TrangThai: {n.TrangThai}; NgayNop: {n.NgayNopDon:yyyy-MM-dd}; HetHan: {n.NgayHetHan:yyyy-MM-dd}"))
                    : "Không tìm thấy bản ghi nhãn hiệu liên quan. Dùng thông tin phí tham khảo.";

                var userText = $"Context (tối đa 5 bản ghi):\n{contextText}\n\nPhí tham khảo:\n{feeFallback}\n\nFAQ tham khảo:\n{faqFallback}\n\nCâu hỏi: {question}\n\nƯu tiên dựa trên Context. Nếu không có dữ liệu phù hợp, sử dụng thông tin phí/FAQ tham khảo và ghi rõ là 'tham khảo'. Nếu vẫn không đủ, hãy nói không đủ dữ liệu. Trả lời tiếng Việt, ngắn gọn, không bịa.";

                var client = _httpClientFactory.CreateClient();
                client.Timeout = TimeSpan.FromSeconds(30);

                var systemPrompt = "Bạn là trợ lý hỗ trợ khách hàng về dịch vụ tra cứu và đăng ký nhãn hiệu (trademark). Ưu tiên dùng Context; nếu thiếu, dùng phí tham khảo được cung cấp và nêu rõ là tham khảo. Nếu câu hỏi ngoài phạm vi hoặc vẫn thiếu dữ liệu, nói rõ không đủ thông tin. Trả lời tiếng Việt, ngắn gọn, chính xác, không bịa.";

                var payload = new
                {
                    contents = new List<object>
                    {
                        new {
                            parts = new List<object>
                            {
                                new { text = userText }
                            }
                        }
                    },
                    systemInstruction = new
                    {
                        parts = new List<object>
                        {
                            new { text = systemPrompt }
                        }
                    },
                    generationConfig = new
                    {
                        maxOutputTokens = 800,
                        temperature = 0.5
                    }
                };

                var json = System.Text.Json.JsonSerializer.Serialize(payload);
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={apiKey}";
                var response = await client.PostAsync(url, content);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    return StatusCode((int)response.StatusCode, new { error = responseBody });

                var result = System.Text.Json.JsonDocument.Parse(responseBody);
                var answer = result.RootElement
                    .GetProperty("candidates")[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text")
                    .GetString();

                return Ok(new { answer, isCanned = false });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }

    public class AskRequest
    {
        public string? Message { get; set; }
    }
}

