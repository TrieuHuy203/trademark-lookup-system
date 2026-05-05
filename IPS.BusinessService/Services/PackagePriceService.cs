using IPS.BusinessService.Interfaces;
using IPS.DAL.Repositories;
using IPS.DomainEntities.SHTT;
using IPS.DomainEntities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace IPS.BusinessService.Services
{
    public class PackagePriceService : IPackagePriceService
    {
        private readonly ShttContext _context;
        private readonly IAdminActivityLogService? _activityLogService;

        public PackagePriceService(ShttContext context, IAdminActivityLogService? activityLogService = null)
        {
            _context = context;
            _activityLogService = activityLogService;
        }

        public async Task<IReadOnlyList<PackagePrice>> GetAllByPackageIdAsync(int packageId, CancellationToken cancellationToken = default)
        {
            var prices = await _context.PackagePrices
                .Where(p => p.PackageId == packageId)
                .AsNoTracking()
                .ToListAsync(cancellationToken);
            return prices.AsReadOnly();
        }

        public async Task<PackagePrice?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.PackagePrices
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        }

        public async Task<PackagePrice> CreateAsync(PackagePrice packagePrice, CancellationToken cancellationToken = default)
        {
            _context.PackagePrices.Add(packagePrice);
            await _context.SaveChangesAsync(cancellationToken);
            
            try
            {
                if (_activityLogService != null)
                {
                    await _activityLogService.LogAsync(
                        adminUserId: null,
                        action: "Create",
                        oldValue: (PackagePrice?)null,
                        newValue: packagePrice,
                        description: $"Tạo giá gói mới: PackageId {packagePrice.PackageId}, Giá {packagePrice.Price}"
                    );
                }
            }
            catch { /* Ignore logging errors */ }

            return packagePrice;
        }

        public async Task<PackagePrice?> UpdateAsync(PackagePrice packagePrice, CancellationToken cancellationToken = default)
        {
            var existing = await _context.PackagePrices.FirstOrDefaultAsync(p => p.Id == packagePrice.Id, cancellationToken);
            if (existing == null) return null;

            var oldPrice = new PackagePrice
            {
                Id = existing.Id,
                PackageId = existing.PackageId,
                Price = existing.Price,
                Currency = existing.Currency,
                BillingPeriod = existing.BillingPeriod,
                EffectiveFrom = existing.EffectiveFrom,
                EffectiveTo = existing.EffectiveTo,
                IsActive = existing.IsActive
            };

            existing.Price = packagePrice.Price;
            existing.Currency = packagePrice.Currency;
            existing.BillingPeriod = packagePrice.BillingPeriod;
            existing.EffectiveFrom = packagePrice.EffectiveFrom;
            existing.EffectiveTo = packagePrice.EffectiveTo;
            existing.IsActive = packagePrice.IsActive;

            await _context.SaveChangesAsync(cancellationToken);

            try
            {
                if (_activityLogService != null)
                {
                    await _activityLogService.LogAsync(
                        adminUserId: null,
                        action: "Update",
                        oldValue: oldPrice,
                        newValue: existing,
                        description: $"Sửa giá gói: PackageId {existing.PackageId}, Giá mới {existing.Price}"
                    );
                }
            }
            catch { /* Ignore logging errors */ }

            return existing;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var existing = await _context.PackagePrices.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
            if (existing == null) return false;

            _context.PackagePrices.Remove(existing);
            await _context.SaveChangesAsync(cancellationToken);

            try
            {
                if (_activityLogService != null)
                {
                    await _activityLogService.LogAsync(
                        adminUserId: null,
                        action: "Delete",
                        oldValue: existing,
                        newValue: (PackagePrice?)null,
                        description: $"Xóa giá gói: PackageId {existing.PackageId}, Giá {existing.Price}"
                    );
                }
            }
            catch { /* Ignore logging errors */ }

            return true;
        }
    }
}
