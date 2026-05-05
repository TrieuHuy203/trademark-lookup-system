using IPS.DomainEntities.SHTT;
using System.Threading.Tasks;

namespace IPS.BusinessService.Interfaces
{
    public interface IPackageService
    {
        Task<Package> GetByIdAsync(int id);
        Task<Package> CreateAsync(Package package);
        Task<Package> UpdateAsync(int id, Package package);
        Task DeleteAsync(int id);
    }
}
