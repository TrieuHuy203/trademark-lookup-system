using System.Collections.Generic;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Threading.Tasks;
using IPS.DomainEntities.SHTT;
using IPS.DomainEntities.Common;

namespace IPS.BusinessService.Interfaces
{
    public interface IRoleService
    {
        Task<PagedResult<Role>> GetPagedRolesAsync(string? q,
            string? displayName,
            bool? isSystem,
            System.DateTime? fromDate,
            System.DateTime? toDate,
            int pageIndex = 1,
            int pageSize = 10);
        Task<Role?> GetRoleByIdAsync(int id);
        Task<IEnumerable<Role>> GetAllRolesAsync();
        Task UpsertRoleAsync(Role role);
        Task<bool> RemoveRoleAsync(int id);
    }
}
