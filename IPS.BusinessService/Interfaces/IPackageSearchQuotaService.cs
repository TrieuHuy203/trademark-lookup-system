using IPS.DomainEntities.SHTT;
using IPS.DomainEntities.Common;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace IPS.BusinessService.Interfaces
{
    public interface IPackageSearchQuotaService
    {
        Task<PagedResult<PackageSearchQuota>> GetPagedPackageSearchQuotasAsync(int pageIndex, int pageSize, int? packageId, bool? isActive);
        Task<PackageSearchQuota?> GetByIdAsync(int packageId);
        Task<PackageSearchQuota> CreateAsync(PackageSearchQuota entity);
        Task<PackageSearchQuota?> UpdateAsync(PackageSearchQuota entity);
        Task<bool> DeleteAsync(int packageId);
    }
}
