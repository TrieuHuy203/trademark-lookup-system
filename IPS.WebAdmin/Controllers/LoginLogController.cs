using System;
using System.Linq;
using System.Threading.Tasks;
using IPS.DomainEntities.Common;
using IPS.DomainEntities.Security;
using IPS.WebAdmin.Auth;
using IPS.WebAdmin.Models;
using IPS.DomainEntities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IPS.WebAdmin.Controllers
{
    [HasPermission(AppPermission.Log_User_View)]
    public class LoginLogController : Controller
    {
        private readonly ShttContext _dbContext;
        private const int DefaultPageSize = 10;

        public LoginLogController(ShttContext dbContext)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        }

        public async Task<IActionResult> Search(LoginLogSearchFilter filter)
        {
            filter ??= new LoginLogSearchFilter();
            if (filter.PageIndex < 1) filter.PageIndex = 1;
            if (filter.PageSize < 1) filter.PageSize = DefaultPageSize;

            var query = from l in _dbContext.LoginLogs
                        join u in _dbContext.UserIpsses on l.UserIpid equals u.Id into lu
                        from u in lu.DefaultIfEmpty()
                        select new LoginLogListItem
                        {
                            Id = l.Id,
                            UserId = l.UserIpid,
                            Email = u != null ? u.Email : string.Empty,
                            FullName = u != null ? ($"{u.FirstName} {u.LastName}").Trim() : string.Empty,
                            Ip = l.Ip,
                            IpCountry = l.Ipcountry,
                            Source = l.Source,
                            DeviceType = l.DeviceType,
                            UserAgent = l.UserAgent,
                            BrowserUniqueId = l.BrowserUniqueId,
                            TimeCreated = l.TimeCreated
                        };

            if (filter.UserId.HasValue)
                query = query.Where(x => x.UserId == filter.UserId.Value);

            if (!string.IsNullOrWhiteSpace(filter.Email))
            {
                var email = filter.Email.Trim();
                query = query.Where(x => x.Email.Contains(email));
            }

            if (!string.IsNullOrWhiteSpace(filter.Ip))
            {
                var ip = filter.Ip.Trim();
                query = query.Where(x => x.Ip.Contains(ip));
            }

            if (filter.Source.HasValue)
                query = query.Where(x => x.Source == filter.Source.Value);

            if (filter.DeviceType.HasValue)
                query = query.Where(x => x.DeviceType == filter.DeviceType.Value);

            if (filter.FromDate.HasValue)
            {
                var fromDate = filter.FromDate.Value.Date;
                query = query.Where(x => x.TimeCreated >= fromDate);
            }

            if (filter.ToDate.HasValue)
            {
                var toDate = filter.ToDate.Value.Date.AddDays(1);
                query = query.Where(x => x.TimeCreated < toDate);
            }

            query = query.OrderByDescending(x => x.TimeCreated);

            var totalItems = await query.CountAsync();
            var data = await query.Skip((filter.PageIndex - 1) * filter.PageSize)
                                   .Take(filter.PageSize)
                                   .ToListAsync();

            var paged = new PagedResult<LoginLogListItem>(filter.PageSize, filter.PageIndex, data, totalItems);

            if (Request.Method == "GET" && Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_List", paged);
            }

            return View(paged);
        }

        public async Task<IActionResult> Detail(long id)
        {
            var log = await (from l in _dbContext.LoginLogs
                             join u in _dbContext.UserIpsses on l.UserIpid equals u.Id into lu
                             from u in lu.DefaultIfEmpty()
                             where l.Id == id
                             select new LoginLogDetailViewModel
                             {
                                 Id = l.Id,
                                 UserId = l.UserIpid,
                                 Email = u != null ? u.Email : string.Empty,
                                 FullName = u != null ? ($"{u.FirstName} {u.LastName}").Trim() : string.Empty,
                                 Ip = l.Ip,
                                 IpCountry = l.Ipcountry,
                                 Source = l.Source,
                                 DeviceType = l.DeviceType,
                                 UserAgent = l.UserAgent,
                                 BrowserUniqueId = l.BrowserUniqueId,
                                 TimeCreated = l.TimeCreated
                             }).FirstOrDefaultAsync();

            if (log == null)
            {
                return NotFound();
            }

            return View(log);
        }
    }
}
