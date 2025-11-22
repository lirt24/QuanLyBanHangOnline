using QLBH_OnlineAPI.Models.ViewModels;

namespace QLBH_OnlineAPI.Services
{
    public interface IRevenueApiService
    {
        Task<DashboardViewModel> GetDashboardDataAsync();
        Task<MonthlyRevenueViewModel> GetMonthlyRevenueAsync(int year);
        Task<List<TopProductViewModel>> GetTopProductsAsync(int count = 10);
        Task<decimal> GetTotalRevenueAsync();
        Task<decimal> GetRevenueByDateRangeAsync(DateTime fromDate, DateTime toDate);
        Task<List<RevenueByMonthViewModel>> GetRevenueByMonthAsync(int year);
        Task<List<RevenueByProductViewModel>> GetRevenueByProductAsync();
        Task<List<RevenueByCustomerViewModel>> GetRevenueByCustomerAsync();
    }

    public class RevenueByMonthViewModel
    {
        public int Month { get; set; }
        public string MonthName { get; set; } = string.Empty;
        public decimal Revenue { get; set; }
        public int OrderCount { get; set; }
        public decimal AverageOrderValue { get; set; }
    }

    public class RevenueByProductViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal Revenue { get; set; }
        public int QuantitySold { get; set; }
        public decimal AveragePrice { get; set; }
    }

    public class RevenueByCustomerViewModel
    {
        public decimal CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public decimal TotalSpent { get; set; }
        public int OrderCount { get; set; }
        public decimal AverageOrderValue { get; set; }
    }
}