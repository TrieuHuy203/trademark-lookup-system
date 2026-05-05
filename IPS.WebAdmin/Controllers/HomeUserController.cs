using System;
using System.IO;
using System.Linq;
using IPS.BusinessService.Services;
using IPS.DomainEntities;
using IPS.DomainEntities.SHTT;
using IPS.WebAdmin.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IPS.WebAdmin.Controllers
{
    // [windsurf]: Controller trang chủ dành cho người dùng thường
    [Authorize]
    public class HomeUserController : Controller
    {
        private readonly ShttContext _context;
        private readonly NhanHieuService _nhanHieuService;
        private readonly IWebHostEnvironment _environment;

        public HomeUserController(ShttContext context, NhanHieuService nhanHieuService, IWebHostEnvironment environment)
        {
            _context = context;
            _nhanHieuService = nhanHieuService;
            _environment = environment;
        }

        // [windsurf]: Hiển thị trang chủ user với dữ liệu packages từ DB
        [HttpGet]
        public async Task<IActionResult> Index(string? keyword = null, int page = 1, int pageSize = 10)
        {
            // Lấy tất cả packages có status = 1 (active) từ database
            var packages = await _context.Packages
                .Where(p => p.Status == 1)
                .Include(p => p.PackagePrices)
                .Include(p => p.PackageFeatures)
                .OrderBy(p => p.Priority)
                .ToListAsync();

            // Đo thời gian tìm kiếm để log
            var sw = System.Diagnostics.Stopwatch.StartNew();
            var searchResult = await _nhanHieuService.SearchAsync(keyword, page, pageSize);
            sw.Stop();

            // Ghi log tìm kiếm nhãn hiệu khi có từ khóa
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                try
                {
                    // Lấy IP thực (ưu tiên X-Forwarded-For nếu sau proxy)
                    var forwardedFor = Request.Headers["X-Forwarded-For"].FirstOrDefault();
                    var ip = !string.IsNullOrWhiteSpace(forwardedFor)
                        ? forwardedFor.Split(',').FirstOrDefault()?.Trim()
                        : HttpContext.Connection.RemoteIpAddress?.ToString();
                    ip ??= "127.0.0.1";

                    // Lấy User-Agent, BrowserUniqueId nếu có cookie
                    var userAgent = Request.Headers["User-Agent"].ToString();
                    Request.Cookies.TryGetValue("browserId", out var browserId);

                    // Lấy UserId từ claims nếu có
                    int? userId = null;
                    var idClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                                  ?? User.FindFirst("sub")?.Value
                                  ?? User.FindFirst("userId")?.Value;
                    if (int.TryParse(idClaim, out var parsedId))
                    {
                        userId = parsedId;
                    }

                    var log = new TrademarkSearchLog
                    {
                        SearchQuery = keyword,
                        Ip = ip,
                        UserAgent = userAgent,
                        TimeCreated = DateTime.UtcNow,
                        MillisecondsResult = sw.ElapsedMilliseconds,
                        // Tổng số kết quả theo phân trang
                        SearchResultCount = searchResult?.TotalItems ?? 0,
                        LuceneDuration = null,
                        UserIpsid = userId,
                        BrowserUniqueId = string.IsNullOrWhiteSpace(browserId) ? null : browserId,
                        LuceneResultCount = null,
                        Ipcountry = null
                    };

                    await _context.TrademarkSearchLogs.AddAsync(log);
                    await _context.SaveChangesAsync();
                }
                catch
                {
                    // Không chặn luồng người dùng nếu ghi log lỗi
                }
            }

            var viewModel = new HomeUserIndexViewModel
            {
                Packages = packages,
                SearchResult = searchResult,
                Keyword = keyword,
                PageIndex = page,
                PageSize = pageSize
            };

            return View(viewModel);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var model = new CreateNhanHieuViewModel
            {
                NgayNopDon = DateTime.Today
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateNhanHieuViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string? logoUrl = null;
            string? phash = null;

            if (model.LogoFile != null && model.LogoFile.Length > 0)
            {
                var allowedExt = new[] { ".png", ".jpg", ".jpeg", ".webp" };
                var ext = Path.GetExtension(model.LogoFile.FileName).ToLowerInvariant();

                if (!allowedExt.Contains(ext))
                {
                    ModelState.AddModelError("LogoFile", "Chỉ hỗ trợ file .png, .jpg, .jpeg, .webp");
                    return View(model);
                }

                var uploadsRoot = Path.Combine(_environment.WebRootPath, "uploads", "logos");
                Directory.CreateDirectory(uploadsRoot);

                var fileName = $"{Guid.NewGuid()}{ext}";
                var filePath = Path.Combine(uploadsRoot, fileName);

                using (var stream = System.IO.File.Create(filePath))
                {
                    await model.LogoFile.CopyToAsync(stream);
                }

                logoUrl = $"/uploads/logos/{fileName}";

                // Gọi API Python để lấy phash
                using (var httpClient = new System.Net.Http.HttpClient())
                {
                    using (var form = new System.Net.Http.MultipartFormDataContent())
                    {
                        using (var fs = System.IO.File.OpenRead(filePath))
                        {
                            var streamContent = new System.Net.Http.StreamContent(fs);
                            form.Add(streamContent, "file", fileName);
                            try
                            {
                                var response = await httpClient.PostAsync("http://localhost:8000/get_phash", form);
                                if (response.IsSuccessStatusCode)
                                {
                                    var json = await response.Content.ReadAsStringAsync();
                                    var obj = Newtonsoft.Json.Linq.JObject.Parse(json);
                                    phash = obj["phash"]?.ToString();
                                }
                            }
                            catch { /* Nếu lỗi thì phash sẽ là null */ }
                        }
                    }
                }
            }

            var entity = new NhanHieu
            {
                // Thông tin đơn cơ bản
                SoDon = model.SoDon,
                NgayNopDon = model.NgayNopDon,
                
                // Thông tin nhãn hiệu
                NhanHieuVi = model.NhanHieuVi,
                NhanHieuEn = model.NhanHieuEn,
                MauSacNhanHieu = model.MauSacNhanHieu,
                KieuCuaMauNhan = model.KieuCuaMauNhan,
                YeuToLoaiTru = model.YeuToLoaiTru,
                NhanHieu571 = model.NhanHieu571,
                NhanHieuDichThuat = model.NhanHieuDichThuat,
                NhomSanPhamDichVu = model.NhomSanPhamDichVu,
                PhanLoaiHinh = model.PhanLoaiHinh,
                TrangThai = model.TrangThai,
                TrangThaiSub = model.TrangThaiSub,
                
                // Thông tin đơn chi tiết
                LoaiDon1 = model.LoaiDon1,
                LoaiDon2 = model.LoaiDon2,
                SoBang = model.SoBang,
                NgayCapBang = model.NgayCapBang,
                NgayHetHan = model.NgayHetHan,
                CongBo = model.CongBo,
                ChiTietVeDuLieuUuTien = model.ChiTietVeDuLieuUuTien,
                
                // Thông tin chủ đơn
                ChuDonTen = model.ChuDonTen,
                ChuDonDiaChi = model.ChuDonDiaChi,
                ChuDonThanhPho = model.ChuDonThanhPho,
                ChuDonFull = model.ChuDonFull,
                
                // Thông tin đại diện SHCN
                DaiDienShcnTen = model.DaiDienShcnTen,
                DaiDienShcnDiaChi = model.DaiDienShcnDiaChi,
                DaiDienShcnFull = model.DaiDienShcnFull,
                
                // Tiến trình xử lý
                TienTrinhXuLy = model.TienTrinhXuLy,
                
                // Logo và metadata
                MauNhanUrl = logoUrl,
                Phash = phash,
                TimeCreated = DateTime.Now,
                LastUpdated = DateTime.Now
            };

            await _nhanHieuService.CreateAsync(entity);

            return RedirectToAction(nameof(Index), new { keyword = model.NhanHieuVi });
        }

        // [windsurf]: Hiển thị trang bảng giá chi tiết
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> PriceList()
        {
            // Lấy tất cả packages có status = 1 (active) từ database
            var packages = await _context.Packages
                .Where(p => p.Status == 1)
                .Include(p => p.PackagePrices.Where(pp => pp.IsActive))
                .Include(p => p.PackageFeatures.OrderBy(f => f.SortOrder))
                .OrderBy(p => p.Priority)
                .ToListAsync();

            return View(packages);
        }
    }
}
