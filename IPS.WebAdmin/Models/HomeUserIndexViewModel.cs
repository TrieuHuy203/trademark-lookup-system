using System.Linq;
using IPS.DomainEntities.Common;
using IPS.DomainEntities.SHTT;

namespace IPS.WebAdmin.Models;

public class HomeUserIndexViewModel
{
    public IEnumerable<Package> Packages { get; set; } = Enumerable.Empty<Package>();

    public PagedResult<NhanHieu>? SearchResult { get; set; }

    public string? Keyword { get; set; }

    public int PageIndex { get; set; } = 1;

    public int PageSize { get; set; } = 10;
}
