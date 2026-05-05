using IPS.BusinessService.Interfaces;
using IPS.DomainEntities.SHTT;
using IPS.DomainEntities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Threading.Tasks;

namespace IPS.WebAdmin.Controllers
{
    public class PackageSearchQuotaController : Controller
    {
        private readonly IPackageSearchQuotaService _service;
        private readonly ShttContext _context;
        private const int DefaultPageSize = 20;

        public PackageSearchQuotaController(IPackageSearchQuotaService service, ShttContext context)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        [Authorize(Policy = "Permission:PackageSearchQuota.View")]
        public async Task<IActionResult> Index(int pageIndex = 1, int pageSize = DefaultPageSize, int? packageId = null, bool? isActive = null)
        {
            var paged = await _service.GetPagedPackageSearchQuotasAsync(pageIndex, pageSize, packageId, isActive);
            ViewBag.PagedResult = paged;
            return View(paged);
        }

        [Authorize(Policy = "Permission:PackageSearchQuota.View")]
        public async Task<IActionResult> Details(int id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        // AJAX endpoint to return JSON details for modal display
        [HttpGet]
        [Authorize(Policy = "Permission:PackageSearchQuota.View")]
        public async Task<IActionResult> GetDetails(int id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null) return NotFound();

            var result = new
            {
                packageId = item.PackageId,
                packageName = item.Package?.Name ?? string.Empty,
                limitPerDay = item.LimitPerDay,
                limitPerDayText = item.LimitPerDay.HasValue ? item.LimitPerDay.Value.ToString("N0") : "Không giới hạn",
                periodDays = item.PeriodDays,
                periodDaysText = item.PeriodDays.HasValue ? item.PeriodDays.Value.ToString() : "-",
                expiresAt = item.ExpiresAt.HasValue ? item.ExpiresAt.Value.ToString("yyyy-MM-dd HH:mm") : null,
                expiresAtText = item.ExpiresAt.HasValue ? item.ExpiresAt.Value.ToString("yyyy-MM-dd HH:mm") : "Không xác định",
                isActive = item.IsActive
            };

            return Json(result);
        }

        [Authorize(Policy = "Permission:PackageSearchQuota.Create")]
        public IActionResult Create()
        {
            ViewBag.PackagesList = _context.Packages.OrderBy(p => p.Priority ?? 0).ToList();
            return View(new PackageSearchQuota { IsActive = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "Permission:PackageSearchQuota.Create")]
        public async Task<IActionResult> Create(PackageSearchQuota model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.PackagesList = _context.Packages.OrderBy(p => p.Priority ?? 0).ToList();
                return View(model);
            }

            await _service.CreateAsync(model);
            TempData["Success"] = "Tạo cấu hình giới hạn gói thành công.";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Policy = "Permission:PackageSearchQuota.Edit")]
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null) return NotFound();
            ViewBag.PackagesList = _context.Packages.OrderBy(p => p.Priority ?? 0).ToList();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "Permission:PackageSearchQuota.Edit")]
        public async Task<IActionResult> Edit(int id, PackageSearchQuota model)
        {
            if (id != model.PackageId) return BadRequest();
            if (!ModelState.IsValid)
            {
                ViewBag.PackagesList = _context.Packages.OrderBy(p => p.Priority ?? 0).ToList();
                return View(model);
            }
            var updated = await _service.UpdateAsync(model);
            if (updated == null) return NotFound();
            TempData["Success"] = "Cập nhật cấu hình thành công.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "Permission:PackageSearchQuota.Delete")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null)
            {
                TempData["Error"] = "Xóa không thành công: mục không tồn tại.";
                return RedirectToAction(nameof(Index));
            }

            var ok = await _service.DeleteAsync(id);
            if (!ok)
            {
                TempData["Error"] = $"Xóa không thành công cho gói '{item.Package?.Name ?? item.PackageId.ToString()}'.";
                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] = $"Đã xóa cấu hình cho gói '{item.Package?.Name ?? item.PackageId.ToString()}' thành công.";
            return RedirectToAction(nameof(Index));
        }
    }
}
