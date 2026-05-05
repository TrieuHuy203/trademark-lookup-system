
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Linq;
using IPS.DomainEntities;
using IPS.DomainEntities.SHTT;
using Newtonsoft.Json.Linq;

namespace IPS.WebAdmin.Controllers
{
    public class ImageSearchController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ShttContext _db;
                // View kiểm tra trùng tên nhãn hiệu (form riêng)
                [HttpGet]
                [Route("/ImageSearch/TrademarkNameCheck")]
                public IActionResult TrademarkNameCheck()
                {
                    return View();
                }
        private readonly string _pythonApiUrl = "http://localhost:8000/phash_search";
        private readonly string _pythonApiDbUrl = "http://localhost:8000/search_db";
        [HttpPost("phash-search-db")]
        public async Task<IActionResult> PhashSearchDb([FromForm] IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { error = "Vui lòng chọn ảnh." });

            var client = _httpClientFactory.CreateClient();
            using var content = new MultipartFormDataContent();
            content.Add(new StreamContent(file.OpenReadStream()), "file", file.FileName);

            var response = await client.PostAsync(_pythonApiDbUrl, content);
            var result = await response.Content.ReadAsStringAsync();
            return Content(result, "application/json");
        }

        public ImageSearchController(IHttpClientFactory httpClientFactory, ShttContext db)
        {
            _httpClientFactory = httpClientFactory;
            _db = db;
        }
        // Kiểm tra trùng tên nhãn hiệu theo nhóm sản phẩm

        [HttpPost]
        [Route("/ImageSearch/CheckDuplicateBrand")]
        public JsonResult CheckDuplicateBrand([FromBody] BrandCheckRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.BrandName) || string.IsNullOrWhiteSpace(req.ProductGroup))
                return Json(new { exists = false });

            // Tìm nhãn hiệu trùng (theo tiếng Việt)
            var duplicate = _db.NhanHieus
                .Where(x => x.NhanHieuVi == req.BrandName && x.NhomSanPhamDichVu == req.ProductGroup)
                .Select(x => new {
                    nhanHieuVi = x.NhanHieuVi,
                    nhomSanPhamDichVu = x.NhomSanPhamDichVu,
                    soDon = x.SoDon,
                    mauNhanUrl = x.MauNhanUrl
                })
                .FirstOrDefault();
            var exists = duplicate != null;
            return Json(new { exists, duplicate });
        }

        public class BrandCheckRequest
        {
            public string BrandName { get; set; }
            public string ProductGroup { get; set; }
        }

        // Action MVC cho upload và so sánh nhãn hiệu bằng ảnh (giao diện web)
        [HttpGet]
        [Route("/ImageSearch/CompareTrademark")]
        public IActionResult CompareTrademark()
        {
            return View();
        }

        [HttpPost]
        [Route("/ImageSearch/CompareTrademark")]
        public async Task<IActionResult> CompareTrademark(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                ViewBag.Error = "Vui lòng chọn ảnh để so sánh.";
                return View();
            }
            // Lưu file upload tạm vào wwwroot/uploads/logos
            var uploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "logos");
            if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            var filePath = Path.Combine(uploads, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            var uploadedUrl = "/uploads/logos/" + fileName;
            ViewBag.UploadedImageUrl = uploadedUrl;
            // Gửi file tới API
            var client = _httpClientFactory.CreateClient();
            using var content = new MultipartFormDataContent();
            content.Add(new StreamContent(System.IO.File.OpenRead(filePath)), "file", file.FileName);
            var response = await client.PostAsync(_pythonApiDbUrl, content);
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Không thể kết nối API so sánh hình ảnh.";
                return View();
            }
            var json = await response.Content.ReadAsStringAsync();
            var data = JObject.Parse(json);
            var results = data["results"]?.ToObject<List<dynamic>>();
            ViewBag.QueryPhash = data["query_phash"]?.ToString();
            ViewBag.Warning = data["warning"]?.ToString();
            ViewBag.ConfirmedBrand = data["confirmed_brand"];
            ViewBag.DebugInfo = data["debug_info"]?.ToObject<List<dynamic>>();
            // Nếu có confirmed_brand thì ưu tiên hiển thị xác nhận này
            if (data["confirmed_brand"] != null)
            {
                // Đưa confirmed_brand lên đầu danh sách nếu chưa có
                var confirmed = data["confirmed_brand"].ToObject<dynamic>();
                if (results == null) results = new List<dynamic>();
                if (!results.Any(r => r.SoDon == confirmed.SoDon))
                    results.Insert(0, confirmed);
            }
            if ((results == null || results.Count == 0) && ViewBag.Warning == null)
            {
                // Nếu có message từ API thì hiển thị
                ViewBag.Error = data["message"]?.ToString() ?? "Không tìm thấy nhãn hiệu phù hợp.";
                return View();
            }
            return View(results);
        }

        [HttpPost("phash-search")]
        public async Task<IActionResult> PhashSearch([FromForm] IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { error = "Vui lòng chọn ảnh." });

            var client = _httpClientFactory.CreateClient();
            using var content = new MultipartFormDataContent();
            content.Add(new StreamContent(file.OpenReadStream()), "file", file.FileName);

            // Có thể thêm top_n, db_folder nếu muốn
            // content.Add(new StringContent("5"), "top_n");
            // content.Add(new StringContent("images_db"), "db_folder");

            var response = await client.PostAsync(_pythonApiUrl, content);
            var result = await response.Content.ReadAsStringAsync();
            return Content(result, "application/json");
        }
    }
}
