using IPS.DomainEntities.SHTT;
using IPS.DomainEntities.Common;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;

namespace IPS.BusinessService.Interfaces
{
    public interface IPackagePriceService
    {
        Task<IReadOnlyList<PackagePrice>> GetAllByPackageIdAsync(int packageId, CancellationToken cancellationToken = default);
        Task<PackagePrice?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<PackagePrice> CreateAsync(PackagePrice packagePrice, CancellationToken cancellationToken = default);
        Task<PackagePrice?> UpdateAsync(PackagePrice packagePrice, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
