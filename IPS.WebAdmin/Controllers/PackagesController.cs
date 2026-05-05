using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using IPS.DomainEntities;
using IPS.BusinessService.Interfaces;
using System.Threading.Tasks;
using System.Linq;
using System;

namespace IPS.WebAdmin.Controllers
{
    public class PackagesController : Controller
    {
        private readonly ShttContext _context;
        private readonly IPackagePriceService _packagePriceService;
        private readonly IPS.BusinessService.Interfaces.IPackageService _packageService;

        public PackagesController(ShttContext context, IPackagePriceService packagePriceService, IPS.BusinessService.Interfaces.IPackageService packageService)
        {
            _context = context;
            _packagePriceService = packagePriceService;
            _packageService = packageService;
        }

        // GET: /Packages
        // Added optional filters: minPrice, maxPrice, status
        [Authorize(Policy = "Permission:PriceConfig.View")]
        public async Task<IActionResult> Index(string? q = null, decimal? minPrice = null, decimal? maxPrice = null, int? status = null, int pageIndex = 1, int pageSize = 3)
        {
            var query = _context.Packages
                .Include(p => p.PackagePrices)
                .Include(p => p.PackageFeatures)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                // filter by package name or feature title
                query = query.Where(p => EF.Functions.Like(p.Name, "%" + q + "%")
                    || p.PackageFeatures.Any(f => EF.Functions.Like(f.Title, "%" + q + "%")));
                ViewBag.SearchQuery = q;
            }

            // filter by package status (if provided)
            if (status.HasValue)
            {
                query = query.Where(p => p.Status == status.Value);
                ViewBag.FilterStatus = status.Value;
            }

            // filter by price range: check active effective PackagePrices OR fallback to Package.Price
            if (minPrice.HasValue || maxPrice.HasValue)
            {
                var now = DateTime.Now;
                decimal? min = minPrice;
                decimal? max = maxPrice;

                query = query.Where(p =>
                    // any active price in effective range matches
                    p.PackagePrices.Any(pp => pp.IsActive && (pp.EffectiveFrom == null || pp.EffectiveFrom <= now) && (pp.EffectiveTo == null || pp.EffectiveTo >= now)
                        && (!min.HasValue || pp.Price >= min.Value)
                        && (!max.HasValue || pp.Price <= max.Value)
                    )
                    // or fallback package default price matches
                    || ((!min.HasValue || p.Price >= min.Value) && (!max.HasValue || p.Price <= max.Value))
                );

                ViewBag.MinPrice = minPrice;
                ViewBag.MaxPrice = maxPrice;
            }

            // total count for pagination
            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            var packages = await query.OrderByDescending(p => p.Priority).Skip((pageIndex - 1) * pageSize).Take(pageSize).ToListAsync();

            ViewBag.Page = pageIndex;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalCount = totalCount;
            ViewBag.TotalPages = totalPages;

            return View(packages);
        }

        // GET: /Packages/Details/5
        [Authorize(Policy = "Permission:PriceConfig.View")]
        public async Task<IActionResult> Details(int id)
        {
            var pkg = await _context.Packages
                .Include(p => p.PackageFeatures)
                .Include(p => p.PackagePrices)
                .FirstOrDefaultAsync(p => p.ID == id);
            if (pkg == null) return NotFound();
            return View(pkg);
        }

        // GET: /Packages/Create
        [Authorize(Policy = "Permission:PriceConfig.Create")]
        public IActionResult Create()
        {
            var model = new IPS.WebAdmin.Models.PackageEditViewModel();
            return View(model);
        }

        // POST: /Packages/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "Permission:PriceConfig.Create")]
        public async Task<IActionResult> Create(IPS.WebAdmin.Models.PackageEditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            using (var tx = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var pkg = new IPS.DomainEntities.SHTT.Package
                    {
                        Name = model.Name,
                        DescriptionJson = model.DescriptionJson,
                        Price = model.Price,
                        DurationDays = model.DurationDays,
                        Status = model.Status,
                        TimeCreated = model.TimeCreated,
                        StartDate = model.StartDate,
                        EndDate = model.EndDate,
                        HistoryLogs = model.HistoryLogs,
                        Type = model.Type,
                        ConfigsJson = model.ConfigsJson,
                        Priority = model.Priority
                    };

                    if (model.Features != null)
                    {
                        foreach (var f in model.Features)
                        {
                            pkg.PackageFeatures.Add(new IPS.DomainEntities.SHTT.PackageFeature
                            {
                                FeatureKey = f.FeatureKey,
                                Title = f.Title,
                                IsIncluded = f.IsIncluded,
                                SortOrder = f.SortOrder
                            });
                        }
                    }

                    // Create package via service (logs to AdminActivityLog)
                    await _packageService.CreateAsync(pkg);

                    // Add prices after package is saved to get the ID
                    if (model.Prices != null)
                    {
                        foreach (var pr in model.Prices)
                        {
                            var newPrice = new IPS.DomainEntities.SHTT.PackagePrice
                            {
                                PackageId = pkg.ID,
                                Price = pr.Price,
                                Currency = pr.Currency,
                                BillingPeriod = pr.BillingPeriod,
                                DurationDays = pr.DurationDays,
                                EffectiveFrom = pr.EffectiveFrom,
                                EffectiveTo = pr.EffectiveTo,
                                IsActive = pr.IsActive
                            };
                            await _packagePriceService.CreateAsync(newPrice);
                        }
                    }

                    await _context.SaveChangesAsync();
                    await tx.CommitAsync();

                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    await tx.RollbackAsync();
                    // Surface the underlying exception message to help debugging in dev environment
                    ModelState.AddModelError(string.Empty, ex.GetBaseException().Message);
                    return View(model);
                }
            }
        }

        // GET: /Packages/Edit/5
        [Authorize(Policy = "Permission:PriceConfig.Edit")]
        public async Task<IActionResult> Edit(int id)
        {
            var pkg = await _context.Packages.Include(p => p.PackageFeatures).Include(p => p.PackagePrices).FirstOrDefaultAsync(p => p.ID == id);
            if (pkg == null) return NotFound();

            var model = new IPS.WebAdmin.Models.PackageEditViewModel
            {
                ID = pkg.ID,
                Name = pkg.Name,
                DescriptionJson = pkg.DescriptionJson,
                Price = pkg.Price,
                DurationDays = pkg.DurationDays,
                Status = pkg.Status,
                TimeCreated = pkg.TimeCreated,
                StartDate = pkg.StartDate,
                EndDate = pkg.EndDate,
                HistoryLogs = pkg.HistoryLogs,
                Type = pkg.Type,
                ConfigsJson = pkg.ConfigsJson,
                Priority = pkg.Priority
            };

            model.Features = pkg.PackageFeatures.Select(f => new IPS.WebAdmin.Models.PackageFeatureDto
            {
                Id = f.Id,
                FeatureKey = f.FeatureKey,
                Title = f.Title,
                IsIncluded = f.IsIncluded,
                SortOrder = f.SortOrder
            }).ToList();

            model.Prices = pkg.PackagePrices.Select(pr => new IPS.WebAdmin.Models.PackagePriceDto
            {
                Id = pr.Id,
                Price = pr.Price,
                Currency = pr.Currency,
                BillingPeriod = pr.BillingPeriod,
                DurationDays = pr.DurationDays,
                EffectiveFrom = pr.EffectiveFrom,
                EffectiveTo = pr.EffectiveTo,
                IsActive = pr.IsActive
            }).ToList();

            return View(model);
        }

        // POST: /Packages/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "Permission:PriceConfig.Edit")]
        public async Task<IActionResult> Edit(int id, IPS.WebAdmin.Models.PackageEditViewModel model)
        {
            if (id != model.ID) return BadRequest();
            if (!ModelState.IsValid) return View(model);

            using (var tx = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var pkg = await _context.Packages.Include(p => p.PackageFeatures).Include(p => p.PackagePrices).FirstOrDefaultAsync(p => p.ID == id);
                    if (pkg == null) return NotFound();

                    pkg.Name = model.Name;
                    pkg.DescriptionJson = model.DescriptionJson;
                    pkg.Price = model.Price;
                    pkg.DurationDays = model.DurationDays;
                    pkg.Status = model.Status;
                    pkg.StartDate = model.StartDate;
                    pkg.EndDate = model.EndDate;
                    pkg.HistoryLogs = model.HistoryLogs;
                    pkg.Type = model.Type;
                    pkg.ConfigsJson = model.ConfigsJson;
                    pkg.Priority = model.Priority;

                    // Replace features: remove existing and add new
                    _context.PackageFeatures.RemoveRange(pkg.PackageFeatures);
                    if (model.Features != null)
                    {
                        foreach (var f in model.Features)
                        {
                            pkg.PackageFeatures.Add(new IPS.DomainEntities.SHTT.PackageFeature
                            {
                                FeatureKey = f.FeatureKey,
                                Title = f.Title,
                                IsIncluded = f.IsIncluded,
                                SortOrder = f.SortOrder
                            });
                        }
                    }

                    // Replace prices: optional simple strategy: remove all and insert new
                    var existingPrices = await _context.PackagePrices.Where(p => p.PackageId == id).ToListAsync();
                    foreach (var oldPrice in existingPrices)
                    {
                        await _packagePriceService.DeleteAsync(oldPrice.Id);
                    }
                    
                    if (model.Prices != null)
                    {
                        foreach (var pr in model.Prices)
                        {
                            var newPrice = new IPS.DomainEntities.SHTT.PackagePrice
                            {
                                PackageId = id,
                                Price = pr.Price,
                                Currency = pr.Currency,
                                BillingPeriod = pr.BillingPeriod,
                                DurationDays = pr.DurationDays,
                                EffectiveFrom = pr.EffectiveFrom,
                                EffectiveTo = pr.EffectiveTo,
                                IsActive = pr.IsActive
                            };
                            await _packagePriceService.CreateAsync(newPrice);
                        }
                    }

                    // Update package via service (logs to AdminActivityLog)
                    await _packageService.UpdateAsync(id, pkg);
                    await tx.CommitAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    await tx.RollbackAsync();
                    ModelState.AddModelError(string.Empty, ex.GetBaseException().Message);
                    return View(model);
                }
            }
        }

        // POST: /Packages/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "Permission:PriceConfig.Delete")]
        public async Task<IActionResult> Delete(int id)
        {
            var pkg = await _context.Packages.FindAsync(id);
            if (pkg == null) return Json(new { success = false, message = "Không tìm thấy gói." });
            // Attempt safe delete: remove dependent child rows first (PackageFeatures, PackagePrices)
            using (var tx = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    // Remove package features
                    var features = _context.PackageFeatures.Where(f => f.PackageId == id);
                    _context.PackageFeatures.RemoveRange(features);

                    // Remove package prices
                    var prices = await _context.PackagePrices.Where(p => p.PackageId == id).ToListAsync();
                    foreach (var price in prices)
                    {
                        await _packagePriceService.DeleteAsync(price.Id);
                    }

                    // Persist removals
                    await _context.SaveChangesAsync();

                    // Delete package via service (logs to AdminActivityLog)
                    await _packageService.DeleteAsync(id);

                    await tx.CommitAsync();
                    return Json(new { success = true });
                }
                catch (DbUpdateException dbEx)
                {
                    await tx.RollbackAsync();
                    return Json(new { success = false, message = dbEx.GetBaseException().Message });
                }
                catch (System.Exception ex)
                {
                    await tx.RollbackAsync();
                    return Json(new { success = false, message = ex.GetBaseException().Message });
                }
            }
        }
    }
}
