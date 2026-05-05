using System.Collections.Generic;

namespace IPS.WebAdmin.Models
{
    public class DashboardViewModel
    {
        public decimal TodayRevenue { get; set; }
        public int VoucherCount { get; set; }
        public int UserCount { get; set; }
        public int TrademarkCount { get; set; }
        public object MonthlyRevenue { get; set; }
        public object DailySearchCount { get; set; }
        public string? MonthlyRevenueJson { get; set; }
        public string? DailySearchCountJson { get; set; }
    }
}
