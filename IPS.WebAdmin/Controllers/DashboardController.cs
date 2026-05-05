using IPS.WebAdmin.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using Newtonsoft.Json;
using IPS.DomainEntities;


namespace IPS.WebAdmin.Controllers
{
    public class DashboardController : Controller
    {
  private readonly ShttContext _db;
public DashboardController(ShttContext db) { _db = db; }

        public IActionResult Index()
        {
            var today = DateTime.Today;
            var model = new DashboardViewModel
            {
                TodayRevenue = _db.UserTransactions.Where(x => x.TimeCreated.Date == today).Sum(x => (decimal?)x.Amount) ?? 0,
                VoucherCount = _db.VoucherCodes.Count(x => !x.IsDeleted),
                UserCount = _db.UserIpsses.Count(x => x.Id > 0),
                TrademarkCount = _db.NhanHieus.Count(),
            };

            var monthlyRevenueList = _db.UserTransactions
                .GroupBy(x => new { x.TimeCreated.Year, x.TimeCreated.Month })
                .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
                .Select(g => new { label = $"{g.Key.Month}/{g.Key.Year}", value = g.Sum(x => x.Amount) })
                .ToList();
            var dailySearchCountList = _db.TrademarkSearchLogs
                .GroupBy(x => x.TimeCreated.Date)
                .OrderBy(g => g.Key)
                .Select(g => new { label = g.Key.ToString("dd/MM/yyyy"), value = g.Count() })
                .ToList();

            var monthlyRevenueObj = new {
                labels = monthlyRevenueList.Select(x => x.label).ToArray(),
                data = monthlyRevenueList.Select(x => x.value).ToArray()
            };
            var dailySearchCountObj = new {
                labels = dailySearchCountList.Select(x => x.label).ToArray(),
                data = dailySearchCountList.Select(x => x.value).ToArray()
            };
            model.MonthlyRevenueJson = JsonConvert.SerializeObject(monthlyRevenueObj);
            model.DailySearchCountJson = JsonConvert.SerializeObject(dailySearchCountObj);
            return View(model);
        }
    }
}
