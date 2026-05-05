using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using AspnetCoreMvcStarter.Models;
using IPS.WebAdmin.Models;
using IPS.DomainEntities;
using Newtonsoft.Json;

namespace AspnetCoreMvcStarter.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ShttContext _db;

    public HomeController(ILogger<HomeController> logger, ShttContext db)
    {
        _logger = logger;
        _db = db;
    }

    public IActionResult Index()
    {
        var today = DateTime.Today;
        var firstDayOfMonth = new DateTime(today.Year, today.Month, 1);
        var firstDayOfLastMonth = firstDayOfMonth.AddMonths(-1);
        var lastDayOfLastMonth = firstDayOfMonth.AddDays(-1);
        var thirtyDaysAgo = today.AddDays(-30);
        
        // Thống kê chính
        var todayRevenue = _db.UserTransactions.Where(x => x.TimeCreated.Date == today).Sum(x => (decimal?)x.Amount) ?? 0;
        var lastMonthRevenue = _db.UserTransactions.Where(x => x.TimeCreated >= firstDayOfLastMonth && x.TimeCreated <= lastDayOfLastMonth).Sum(x => (decimal?)x.Amount) ?? 0;
        var thisMonthRevenue = _db.UserTransactions.Where(x => x.TimeCreated >= firstDayOfMonth).Sum(x => (decimal?)x.Amount) ?? 0;
        
        var userCount = _db.UserIpsses.Count(x => x.Id > 0);
        var lastMonthUserCount = _db.UserIpsses.Count(x => x.TimeCreated < firstDayOfMonth);
        
        var todaySearches = _db.TrademarkSearchLogs.Count(x => x.TimeCreated.Date == today);
        var yesterdaySearches = _db.TrademarkSearchLogs.Count(x => x.TimeCreated.Date == today.AddDays(-1));
        
        var model = new HomeDashboardViewModel
        {
            TodayRevenue = todayRevenue,
            VoucherCount = _db.VoucherCodes.Count(x => !x.IsDeleted),
            UserCount = userCount,
            TrademarkCount = _db.NhanHieus.Count(),
            NewUsersThisMonth = _db.UserIpsses.Count(x => x.TimeCreated >= firstDayOfMonth),
            ActiveSubscriptions = _db.UserSubscriptions.Count(x => x.Status == 1 && x.EndDate >= today),
            
            // Xu hướng tăng trưởng
            RevenueGrowthPercent = lastMonthRevenue > 0 ? ((thisMonthRevenue - lastMonthRevenue) / lastMonthRevenue * 100) : 0,
            UserGrowthPercent = lastMonthUserCount > 0 ? ((userCount - lastMonthUserCount) / (decimal)lastMonthUserCount * 100) : 0,
            SearchGrowthPercent = yesterdaySearches > 0 ? ((todaySearches - yesterdaySearches) / (decimal)yesterdaySearches * 100) : 0,
            
            // Cảnh báo
            TrademarksExpiringSoon = _db.NhanHieus.Count(x => x.NgayHetHan != null && x.NgayHetHan >= today && x.NgayHetHan <= today.AddDays(30)),
            SubscriptionsExpiringSoon = _db.UserSubscriptions.Count(x => x.Status == 1 && x.EndDate >= today && x.EndDate <= today.AddDays(7)),
            ExpiredVouchers = _db.VoucherCodes.Count(x => !x.IsDeleted && x.EndDate < today),
        };

        // Hoạt động gần đây (10 người dùng mới nhất)
        model.RecentActivities = _db.UserIpsses
            .OrderByDescending(x => x.TimeCreated)
            .Take(10)
            .Select(x => new RecentActivity
            {
                UserName = x.FirstName + " " + x.LastName,
                Action = "Đăng ký tài khoản",
                TimeCreated = x.TimeCreated
            })
            .ToList();
            
        // Giao dịch gần đây
        model.RecentTransactions = _db.UserTransactions
            .OrderByDescending(x => x.TimeCreated)
            .Take(10)
            .Select(x => new RecentTransaction
            {
                UserName = _db.UserIpsses.Where(u => u.Id == x.UserId).Select(u => u.FirstName + " " + u.LastName).FirstOrDefault(),
                Amount = x.Amount,
                Type = x.Type == 1 ? "Nạp tiền" : (x.Type == 2 ? "Thanh toán" : (x.Type == 3 ? "Hoàn tiền" : "Thưởng")),
                TimeCreated = x.TimeCreated
            })
            .ToList();

        // Doanh thu theo tháng
        var monthlyRevenueList = _db.UserTransactions
            .GroupBy(x => new { x.TimeCreated.Year, x.TimeCreated.Month })
            .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
            .Select(g => new { label = $"{g.Key.Month}/{g.Key.Year}", value = g.Sum(x => x.Amount) })
            .ToList();
            
        // Lượt tìm kiếm theo ngày (30 ngày gần nhất)
        var dailySearchCountList = _db.TrademarkSearchLogs
            .Where(x => x.TimeCreated >= thirtyDaysAgo)
            .GroupBy(x => x.TimeCreated.Date)
            .OrderBy(g => g.Key)
            .Select(g => new { label = g.Key.ToString("dd/MM"), value = g.Count() })
            .ToList();
            
        // Top từ khóa tìm kiếm
        var topSearchKeywordsList = _db.TrademarkSearchLogs
            .GroupBy(x => x.SearchQuery)
            .OrderByDescending(g => g.Count())
            .Take(10)
            .Select(g => new { label = g.Key, value = g.Count() })
            .ToList();
            
        // Số nhãn hiệu đăng ký mới theo tháng
        var monthlyNewTrademarksList = _db.NhanHieus
            .GroupBy(x => new { x.NgayNopDon.Year, x.NgayNopDon.Month })
            .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
            .Select(g => new { label = $"{g.Key.Month}/{g.Key.Year}", value = g.Count() })
            .ToList();
            
        // Lượt đăng nhập theo ngày (30 ngày gần nhất)
        var dailyLoginCountList = _db.LoginLogs
            .Where(x => x.TimeCreated >= thirtyDaysAgo)
            .GroupBy(x => x.TimeCreated.Date)
            .OrderBy(g => g.Key)
            .Select(g => new { label = g.Key.ToString("dd/MM"), value = g.Count() })
            .ToList();

        // Chuyển đổi sang JSON
        model.MonthlyRevenueJson = JsonConvert.SerializeObject(new {
            labels = monthlyRevenueList.Select(x => x.label).ToArray(),
            data = monthlyRevenueList.Select(x => x.value).ToArray()
        });
        model.DailySearchCountJson = JsonConvert.SerializeObject(new {
            labels = dailySearchCountList.Select(x => x.label).ToArray(),
            data = dailySearchCountList.Select(x => x.value).ToArray()
        });
        model.TopSearchKeywordsJson = JsonConvert.SerializeObject(new {
            labels = topSearchKeywordsList.Select(x => x.label).ToArray(),
            data = topSearchKeywordsList.Select(x => x.value).ToArray()
        });
        model.MonthlyNewTrademarksJson = JsonConvert.SerializeObject(new {
            labels = monthlyNewTrademarksList.Select(x => x.label).ToArray(),
            data = monthlyNewTrademarksList.Select(x => x.value).ToArray()
        });
        model.DailyLoginCountJson = JsonConvert.SerializeObject(new {
            labels = dailyLoginCountList.Select(x => x.label).ToArray(),
            data = dailyLoginCountList.Select(x => x.value).ToArray()
        });

        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
