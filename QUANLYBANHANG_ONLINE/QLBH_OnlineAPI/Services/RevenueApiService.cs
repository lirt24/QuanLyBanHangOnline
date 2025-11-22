using Microsoft.EntityFrameworkCore;
using QLBH_OnlineAPI.Models;
using QLBH_OnlineAPI.Models.ViewModels;

namespace QLBH_OnlineAPI.Services
{
    public class RevenueApiService : IRevenueApiService
    {
        private readonly DbQuanlybanhangContext _context;
        private readonly ILogger<RevenueApiService> _logger;

        public RevenueApiService(DbQuanlybanhangContext context, ILogger<RevenueApiService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<DashboardViewModel> GetDashboardDataAsync()
        {
            try
            {
                var dashboard = new DashboardViewModel();

                // Get basic counts
                dashboard.TotalProducts = await _context.TbSanphams.CountAsync();
                dashboard.TotalCustomers = await _context.TbKhanhhangs.CountAsync();
                dashboard.TotalOrders = await _context.TbHoadons.CountAsync();
                dashboard.TotalRevenue = await _context.TbHoadons.SumAsync(h => h.Tongtien ?? 0);

                // Get recent orders
                var recentOrders = await _context.TbHoadons
                    .Include(h => h.MakhachhangNavigation)
                    .OrderByDescending(h => h.Ngay)
                    .Take(5)
                    .Select(h => new RecentOrderViewModel
                    {
                        OrderId = h.Mahoadon,
                        CustomerName = h.MakhachhangNavigation!.Hoten ?? "N/A",
                        OrderDate = h.Ngay ?? DateTime.Now,
                        TotalAmount = h.Tongtien ?? 0,
                        Status = "Completed" // Default status
                    })
                    .ToListAsync();

                dashboard.RecentOrders = recentOrders;

                // Get top products
                var topProducts = await GetTopProductsAsync(5);
                dashboard.TopProducts = topProducts;

                // Get monthly revenue
                var monthlyRevenue = await GetMonthlyRevenueAsync(DateTime.Now.Year);
                dashboard.MonthlyRevenue = monthlyRevenue;

                return dashboard;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting dashboard data");
                throw;
            }
        }

        public async Task<MonthlyRevenueViewModel> GetMonthlyRevenueAsync(int year)
        {
            try
            {
                var monthlyData = await _context.TbHoadons
                    .Where(h => h.Ngay!.Value.Year == year)
                    .GroupBy(h => h.Ngay!.Value.Month)
                    .Select(g => new
                    {
                        Month = g.Key,
                        Revenue = g.Sum(h => h.Tongtien ?? 0)
                    })
                    .OrderBy(x => x.Month)
                    .ToListAsync();

                var result = new MonthlyRevenueViewModel();
                
                // Initialize all 12 months
                for (int i = 1; i <= 12; i++)
                {
                    var monthName = new DateTime(year, i, 1).ToString("MMM");
                    result.Months.Add(monthName);
                    
                    var monthData = monthlyData.FirstOrDefault(x => x.Month == i);
                    result.Revenues.Add(monthData?.Revenue ?? 0);
                }

                // Calculate current and last month
                var currentMonth = DateTime.Now.Month;
                var lastMonth = currentMonth == 1 ? 12 : currentMonth - 1;
                
                result.CurrentMonthRevenue = result.Revenues[currentMonth - 1];
                result.LastMonthRevenue = result.Revenues[lastMonth - 1];
                
                if (result.LastMonthRevenue > 0)
                {
                    result.GrowthPercentage = ((result.CurrentMonthRevenue - result.LastMonthRevenue) / result.LastMonthRevenue) * 100;
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting monthly revenue for year: {Year}", year);
                throw;
            }
        }

        public async Task<List<TopProductViewModel>> GetTopProductsAsync(int count = 10)
        {
            try
            {
                var topProducts = await _context.TbChitiethoadons
                    .Include(ct => ct.MasanphamNavigation)
                    .GroupBy(ct => new { ct.Masanpham, ct.MasanphamNavigation!.Tensanpham })
                    .Select(g => new TopProductViewModel
                    {
                        ProductId = g.Key.Masanpham ?? 0,
                        ProductName = g.Key.Tensanpham ?? "N/A",
                        QuantitySold = (int)g.Sum(ct => ct.Soluong ?? 0),
                        Revenue = g.Sum(ct => (ct.Soluong ?? 0) * (ct.Dongia ?? 0))
                    })
                    .OrderByDescending(p => p.Revenue)
                    .Take(count)
                    .ToListAsync();

                return topProducts;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting top products");
                throw;
            }
        }

        public async Task<decimal> GetTotalRevenueAsync()
        {
            try
            {
                return await _context.TbHoadons.SumAsync(h => h.Tongtien ?? 0);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting total revenue");
                throw;
            }
        }

        public async Task<decimal> GetRevenueByDateRangeAsync(DateTime fromDate, DateTime toDate)
        {
            try
            {
                return await _context.TbHoadons
                    .Where(h => h.Ngay >= fromDate && h.Ngay <= toDate)
                    .SumAsync(h => h.Tongtien ?? 0);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting revenue by date range: {FromDate} - {ToDate}", fromDate, toDate);
                throw;
            }
        }

        public async Task<List<RevenueByMonthViewModel>> GetRevenueByMonthAsync(int year)
        {
            try
            {
                var monthlyData = await _context.TbHoadons
                    .Where(h => h.Ngay!.Value.Year == year)
                    .GroupBy(h => h.Ngay!.Value.Month)
                    .Select(g => new RevenueByMonthViewModel
                    {
                        Month = g.Key,
                        MonthName = new DateTime(year, g.Key, 1).ToString("MMMM"),
                        Revenue = g.Sum(h => h.Tongtien ?? 0),
                        OrderCount = g.Count(),
                        AverageOrderValue = g.Average(h => h.Tongtien ?? 0)
                    })
                    .OrderBy(x => x.Month)
                    .ToListAsync();

                return monthlyData;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting revenue by month for year: {Year}", year);
                throw;
            }
        }

        public async Task<List<RevenueByProductViewModel>> GetRevenueByProductAsync()
        {
            try
            {
                var productRevenue = await _context.TbChitiethoadons
                    .Include(ct => ct.MasanphamNavigation)
                    .GroupBy(ct => new { ct.Masanpham, ct.MasanphamNavigation!.Tensanpham })
                    .Select(g => new RevenueByProductViewModel
                    {
                        ProductId = g.Key.Masanpham ?? 0,
                        ProductName = g.Key.Tensanpham ?? "N/A",
                        Revenue = g.Sum(ct => (ct.Soluong ?? 0) * (ct.Dongia ?? 0)),
                        QuantitySold = (int)g.Sum(ct => ct.Soluong ?? 0),
                        AveragePrice = g.Average(ct => ct.Dongia ?? 0)
                    })
                    .OrderByDescending(p => p.Revenue)
                    .ToListAsync();

                return productRevenue;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting revenue by product");
                throw;
            }
        }

        public async Task<List<RevenueByCustomerViewModel>> GetRevenueByCustomerAsync()
        {
            try
            {
                var customerRevenue = await _context.TbHoadons
                    .Include(h => h.MakhachhangNavigation)
                    .GroupBy(h => new { h.Makhachhang, h.MakhachhangNavigation!.Hoten })
                    .Select(g => new RevenueByCustomerViewModel
                    {
                        CustomerId = g.Key.Makhachhang ?? 0,
                        CustomerName = g.Key.Hoten ?? "N/A",
                        TotalSpent = g.Sum(h => h.Tongtien ?? 0),
                        OrderCount = g.Count(),
                        AverageOrderValue = g.Average(h => h.Tongtien ?? 0)
                    })
                    .OrderByDescending(c => c.TotalSpent)
                    .ToListAsync();

                return customerRevenue;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting revenue by customer");
                throw;
            }
        }
    }
}