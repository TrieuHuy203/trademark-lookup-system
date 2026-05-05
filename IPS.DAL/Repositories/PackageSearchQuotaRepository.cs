using IPS.DomainEntities;
using IPS.DomainEntities.SHTT;
using IPS.DomainEntities.Common;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IPS.DAL.Repositories
{
    public class PackageSearchQuotaRepository
    {
        private readonly ShttContext _context;

        public PackageSearchQuotaRepository(ShttContext context)
        {
            _context = context;
        }

        public async Task<PackageSearchQuota> AddAsync(PackageSearchQuota entity)
        {
            _context.PackageSearchQuotas.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<PackageSearchQuota?> UpdateAsync(PackageSearchQuota entity)
        {
            var existing = await _context.PackageSearchQuotas.FindAsync(entity.PackageId);
            if (existing == null) return null;
            existing.LimitPerDay = entity.LimitPerDay;
            existing.PeriodDays = entity.PeriodDays;
            existing.ExpiresAt = entity.ExpiresAt;
            existing.IsActive = entity.IsActive;
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int packageId)
        {
            var existing = await _context.PackageSearchQuotas.FindAsync(packageId);
            if (existing == null) return false;
            _context.PackageSearchQuotas.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<PackageSearchQuota>> GetAllAsync()
        {
            return await _context.PackageSearchQuotas
                .Include(pq => pq.Package)
                .ToListAsync();
        }

        public async Task<PackageSearchQuota?> GetByIdAsync(int packageId)
        {
            return await _context.PackageSearchQuotas
                .Include(pq => pq.Package)
                .FirstOrDefaultAsync(pq => pq.PackageId == packageId);
        }

        public async Task<PagedResult<PackageSearchQuota>> GetPagedPackageSearchQuotasAsync(int pageIndex, int pageSize, int? packageId, bool? isActive)
        {
            pageIndex = pageIndex < 1 ? 1 : pageIndex;

            var query = _context.PackageSearchQuotas
                .Include(pq => pq.Package)
                .AsQueryable();

            if (packageId.HasValue)
            {
                query = query.Where(q => q.PackageId == packageId.Value);
            }

            if (isActive.HasValue)
            {
                query = query.Where(q => q.IsActive == isActive.Value);
            }

            var total = await query.CountAsync();

            var data = await query
                .OrderBy(q => q.PackageId)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<PackageSearchQuota>(pageSize, pageIndex, data, total);
        }
    }
}
