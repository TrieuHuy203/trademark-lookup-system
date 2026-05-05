using IPS.DomainEntities;
using IPS.DomainEntities.Common;
using IPS.DomainEntities.SHTT;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace IPS.DAL.Repositories;

// Repository tra cứu dữ liệu bảng NhanHieu
public class NhanHieuRepository
{
    private readonly ShttContext _context;

    public NhanHieuRepository(ShttContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<NhanHieu>> SearchAsync(string? keyword, int pageIndex, int pageSize)
    {
        pageIndex = pageIndex < 1 ? 1 : pageIndex;
        pageSize = pageSize < 1 ? 10 : pageSize;

        var query = _context.NhanHieus
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var kw = keyword.Trim();
            query = query.Where(x =>
                x.SoDon.Contains(kw) ||
                (x.NhanHieuVi != null && x.NhanHieuVi.Contains(kw)) ||
                (x.NhanHieuEn != null && x.NhanHieuEn.Contains(kw)) ||
                (x.ChuDonTen != null && x.ChuDonTen.Contains(kw)));
        }

        var totalItems = await query.CountAsync();

        var data = await query
            .OrderByDescending(x => x.NgayNopDon)
            .ThenBy(x => x.AutoNumber)
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<NhanHieu>(pageSize, pageIndex, data, totalItems);
    }

    public async Task<NhanHieu> AddAsync(NhanHieu entity)
    {
        if (entity.AutoNumber == 0)
        {
            var currentMax = await _context.NhanHieus.MaxAsync(x => (long?)x.AutoNumber) ?? 0;
            entity.AutoNumber = currentMax + 1;
        }
        _context.NhanHieus.Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }
}
