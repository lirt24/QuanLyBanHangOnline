namespace QLBH_OnlineAPI.Models.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalProducts { get; set; }
        public int TotalCustomers { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public List<RecentOrderViewModel> RecentOrders { get; set; } = new();
        public List<TopProductViewModel> TopProducts { get; set; } = new();
        public MonthlyRevenueViewModel MonthlyRevenue { get; set; } = new();
    }

    public class RecentOrderViewModel
    {
        public int OrderId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    public class TopProductViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int QuantitySold { get; set; }
        public decimal Revenue { get; set; }
    }

    public class MonthlyRevenueViewModel
    {
        public List<string> Months { get; set; } = new();
        public List<decimal> Revenues { get; set; } = new();
        public decimal CurrentMonthRevenue { get; set; }
        public decimal LastMonthRevenue { get; set; }
        public decimal GrowthPercentage { get; set; }
    }
}