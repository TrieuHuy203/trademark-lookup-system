using IPS.DAL.Repositories;
using IPS.DomainEntities.SHTT;
using IPS.DomainEntities.Common;
using IPS.BusinessService.Interfaces;
using System.Threading.Tasks;

namespace IPS.BusinessService.Services
{
    public class PackageSearchQuotaService : IPackageSearchQuotaService
    {
        private readonly PackageSearchQuotaRepository _repo;
        private readonly IAdminActivityLogService? _activityLogService;

        public PackageSearchQuotaService(PackageSearchQuotaRepository repo, IAdminActivityLogService? activityLogService = null)
        {
            _repo = repo;
            _activityLogService = activityLogService;
        }

        public async Task<PagedResult<PackageSearchQuota>> GetPagedPackageSearchQuotasAsync(int pageIndex, int pageSize, int? packageId, bool? isActive)
        {
            return await _repo.GetPagedPackageSearchQuotasAsync(pageIndex, pageSize, packageId, isActive);
        }

        public async Task<PackageSearchQuota?> GetByIdAsync(int packageId)
        {
            return await _repo.GetByIdAsync(packageId);
        }

        public async Task<PackageSearchQuota> CreateAsync(PackageSearchQuota entity)
        {
            var result = await _repo.AddAsync(entity);
            try
            {
                if (_activityLogService != null)
                {
                    await _activityLogService.LogAsync(
                        adminUserId: null,
                        action: "Create",
                        oldValue: (PackageSearchQuota?)null,
                        newValue: result,
                        description: $"Tạo gói tìm kiếm mới: PackageId {result.PackageId}"
                    );
                }
            }
            catch { /* Ignore logging errors */ }
            return result;
        }

        public async Task<PackageSearchQuota?> UpdateAsync(PackageSearchQuota entity)
        {
            var existing = await _repo.GetByIdAsync(entity.PackageId);
            var oldPackage = existing != null ? new PackageSearchQuota 
            { 
                PackageId = existing.PackageId, 
                LimitPerDay = existing.LimitPerDay, 
                PeriodDays = existing.PeriodDays,
                ExpiresAt = existing.ExpiresAt,
                IsActive = existing.IsActive
            } : null;
            
            var result = await _repo.UpdateAsync(entity);
            try
            {
                if (_activityLogService != null && result != null)
                {
                    await _activityLogService.LogAsync(
                        adminUserId: null,
                        action: "Update",
                        oldValue: oldPackage,
                        newValue: result,
                        description: $"Cập nhật gói tìm kiếm: PackageId {result.PackageId}"
                    );
                }
            }
            catch { /* Ignore logging errors */ }
            return result;
        }

        public async Task<bool> DeleteAsync(int packageId)
        {
            var existing = await _repo.GetByIdAsync(packageId);
            var result = await _repo.DeleteAsync(packageId);
            try
            {
                if (_activityLogService != null && existing != null)
                {
                    await _activityLogService.LogAsync(
                        adminUserId: null,
                        action: "Delete",
                        oldValue: existing,
                        newValue: (PackageSearchQuota?)null,
                        description: $"Xóa gói tìm kiếm: PackageId {existing.PackageId}"
                    );
                }
            }
            catch { /* Ignore logging errors */ }
            return result;
        }
    }
}
