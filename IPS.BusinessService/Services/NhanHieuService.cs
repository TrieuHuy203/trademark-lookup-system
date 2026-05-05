using IPS.DAL.Repositories;
using IPS.DomainEntities.Common;
using IPS.DomainEntities.SHTT;

namespace IPS.BusinessService.Services;

public class NhanHieuService
{
    private readonly NhanHieuRepository _nhanHieuRepository;

    public NhanHieuService(NhanHieuRepository nhanHieuRepository)
    {
        _nhanHieuRepository = nhanHieuRepository;
    }

    public Task<PagedResult<NhanHieu>> SearchAsync(string? keyword, int pageIndex = 1, int pageSize = 10)
    {
        return _nhanHieuRepository.SearchAsync(keyword, pageIndex, pageSize);
    }

    public Task<NhanHieu> CreateAsync(NhanHieu entity)
    {
        return _nhanHieuRepository.AddAsync(entity);
    }
}
