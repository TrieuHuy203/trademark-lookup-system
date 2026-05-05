using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using IPS.BusinessService.Interfaces;
using IPS.DAL.Repositories;
using IPS.DomainEntities.SHTT;
using IPS.DomainEntities.Common;

namespace IPS.BusinessService.Services
{
    public class RoleService : IRoleService
    {
        private readonly RoleRepository _repo;

        public RoleService(RoleRepository repo)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
        }

        public async Task<Role?> GetRoleByIdAsync(int id)
        {
            return await _repo.GetRoleByIdAsync(id);
        }

        public async Task<PagedResult<Role>> GetPagedRolesAsync(string? q, string? displayName, bool? isSystem, DateTime? fromDate, DateTime? toDate, int pageIndex = 1, int pageSize = 10)
        {
            return await _repo.GetPagedRolesAsync(q, displayName, isSystem, fromDate, toDate, pageIndex, pageSize);
        }

        public async Task<IEnumerable<Role>> GetAllRolesAsync()
        {
            return await _repo.GetAllRolesAsync();
        }

        public async Task UpsertRoleAsync(Role role)
        {
            if (role == null) throw new ArgumentNullException(nameof(role));
            await _repo.UpsertRoleAsync(role);
        }

        public async Task<bool> RemoveRoleAsync(int id)
        {
            return await _repo.RemoveRoleAsync(id);
        }
    }
}
