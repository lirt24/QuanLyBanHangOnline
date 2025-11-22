using QLBH_OnlineAPI.Models.ViewModels;

namespace QLBH_OnlineAPI.Services
{
    public interface IAdminApiService
    {
        // Dashboard
        Task<DashboardViewModel> GetDashboardAsync();
        
        // Products Management
        Task<ProductListViewModel> GetProductsAsync(int page = 1, int pageSize = 10, string search = "", int? categoryId = null);
        Task<ProductViewModel?> GetProductAsync(int id);
        Task<ProductViewModel> CreateProductAsync(CreateProductViewModel model);
        Task<bool> UpdateProductAsync(int id, ProductViewModel model);
        Task<bool> DeleteProductAsync(int id);
        
        // Customers Management
        Task<CustomerListViewModel> GetCustomersAsync(int page = 1, int pageSize = 10, string search = "");
        Task<CustomerDetailViewModel?> GetCustomerAsync(decimal id);
        Task<bool> DeleteCustomerAsync(decimal id);
        
        // Orders Management
        Task<OrderListViewModel> GetOrdersAsync(int page = 1, int pageSize = 10, string search = "", string status = "");
        Task<OrderDetailViewModel?> GetOrderAsync(int id);
        Task<bool> UpdateOrderStatusAsync(int id, string status);
        Task<bool> DeleteOrderAsync(int id);
        
        // Categories Management
        Task<List<CategorySelectItem>> GetCategoriesAsync();
        Task<bool> CreateCategoryAsync(string name, string description);
        Task<bool> UpdateCategoryAsync(int id, string name, string description);
        Task<bool> DeleteCategoryAsync(int id);
        
        // Statistics
        Task<AdminStatisticsViewModel> GetStatisticsAsync();
    }

    public class AdminStatisticsViewModel
    {
        public int TotalProducts { get; set; }
        public int TotalCustomers { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int PendingOrders { get; set; }
        public int LowStockProducts { get; set; }
        public decimal TodayRevenue { get; set; }
        public int TodayOrders { get; set; }
        public List<MonthlyStatsViewModel> MonthlyStats { get; set; } = new();
    }

    public class MonthlyStatsViewModel
    {
        public string Month { get; set; } = string.Empty;
        public decimal Revenue { get; set; }
        public int Orders { get; set; }
        public int NewCustomers { get; set; }
    }
}