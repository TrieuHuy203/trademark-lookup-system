namespace IPS.WebAdmin.Models
{
    public class HomeDashboardViewModel
    {
        // Thống kê chính
        public decimal TodayRevenue { get; set; }
        public int VoucherCount { get; set; }
        public int UserCount { get; set; }
        public int TrademarkCount { get; set; }
        public int NewUsersThisMonth { get; set; }
        public int ActiveSubscriptions { get; set; }
        
        // Xu hướng tăng trưởng
        public decimal RevenueGrowthPercent { get; set; }
        public decimal UserGrowthPercent { get; set; }
        public decimal SearchGrowthPercent { get; set; }
        
        // Cảnh báo
        public int TrademarksExpiringSoon { get; set; }
        public int SubscriptionsExpiringSoon { get; set; }
        public int ExpiredVouchers { get; set; }
        
        // Biểu đồ JSON
        public string? MonthlyRevenueJson { get; set; }
        public string? DailySearchCountJson { get; set; }
        public string? TopSearchKeywordsJson { get; set; }
        public string? MonthlyNewTrademarksJson { get; set; }
        public string? DailyLoginCountJson { get; set; }
        
        // Hoạt động gần đây
        public List<RecentActivity>? RecentActivities { get; set; }
        public List<RecentTransaction>? RecentTransactions { get; set; }
    }
    
    public class RecentActivity
    {
        public string? UserName { get; set; }
        public string? Action { get; set; }
        public DateTime TimeCreated { get; set; }
    }
    
    public class RecentTransaction
    {
        public string? UserName { get; set; }
        public decimal Amount { get; set; }
        public string? Type { get; set; }
        public DateTime TimeCreated { get; set; }
    }
}
