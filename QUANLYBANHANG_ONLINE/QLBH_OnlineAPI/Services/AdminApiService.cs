using Microsoft.EntityFrameworkCore;
using QLBH_OnlineAPI.Models;
using QLBH_OnlineAPI.Models.ViewModels;

namespace QLBH_OnlineAPI.Services
{
    public class AdminApiService : IAdminApiService
    {
        private readonly DbQuanlybanhangContext _context;
        private readonly IRevenueApiService _revenueService;
        private readonly ILogger<AdminApiService> _logger;

        public AdminApiService(
            DbQuanlybanhangContext context, 
            IRevenueApiService revenueService,
            ILogger<AdminApiService> logger)
        {
            _context = context;
            _revenueService = revenueService;
            _logger = logger;
        }

        public async Task<DashboardViewModel> GetDashboardAsync()
        {
            try
            {
                return await _revenueService.GetDashboardDataAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting dashboard data");
                throw;
            }
        }

        public async Task<ProductListViewModel> GetProductsAsync(int page = 1, int pageSize = 10, string search = "", int? categoryId = null)
        {
            try
            {
                var query = _context.TbSanphams
                    .Include(p => p.MadanhmucNavigation)
                    .AsQueryable();

                // Apply filters
                if (!string.IsNullOrEmpty(search))
                {
                    query = query.Where(p => p.Tensanpham!.Contains(search) || p.Mota!.Contains(search));
                }

                if (categoryId.HasValue)
                {
                    query = query.Where(p => p.Madanhmuc == categoryId.Value);
                }

                var totalCount = await query.CountAsync();
                
                var products = await query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(p => new ProductViewModel
                    {
                        ProductId = p.Masanpham,
                        ProductName = p.Tensanpham ?? "",
                        Description = p.Mota ?? "",
                        Price = p.Dongia ?? 0,
                        Quantity = (int)(p.Soluong ?? 0),
                        ImageUrl = p.Hinhanh ?? "",
                        CategoryId = p.Madanhmuc ?? 0,
                        CategoryName = p.MadanhmucNavigation!.Tendanhmuc ?? "",
                        IsActive = true
                    })
                    .ToListAsync();

                return new ProductListViewModel
                {
                    Products = products,
                    TotalCount = totalCount,
                    PageNumber = page,
                    PageSize = pageSize,
                    SearchKeyword = search,
                    CategoryFilter = categoryId
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting products list");
                throw;
            }
        }

        public async Task<ProductViewModel?> GetProductAsync(int id)
        {
            try
            {
                var product = await _context.TbSanphams
                    .Include(p => p.MadanhmucNavigation)
                    .FirstOrDefaultAsync(p => p.Masanpham == id);

                if (product == null) return null;

                return new ProductViewModel
                {
                    ProductId = product.Masanpham,
                    ProductName = product.Tensanpham ?? "",
                    Description = product.Mota ?? "",
                    Price = product.Dongia ?? 0,
                    Quantity = (int)(product.Soluong ?? 0),
                    ImageUrl = product.Hinhanh ?? "",
                    CategoryId = product.Madanhmuc ?? 0,
                    CategoryName = product.MadanhmucNavigation?.Tendanhmuc ?? ""
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting product: {ProductId}", id);
                throw;
            }
        }

        public async Task<ProductViewModel> CreateProductAsync(CreateProductViewModel model)
        {
            try
            {
                var product = new TbSanpham
                {
                    Tensanpham = model.ProductName,
                    Mota = model.Description,
                    Dongia = model.Price,
                    Soluong = model.Quantity,
                    Hinhanh = model.ImageUrl,
                    Madanhmuc = model.CategoryId
                };

                _context.TbSanphams.Add(product);
                await _context.SaveChangesAsync();

                return await GetProductAsync(product.Masanpham) ?? new ProductViewModel();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating product: {ProductName}", model.ProductName);
                throw;
            }
        }

        public async Task<bool> UpdateProductAsync(int id, ProductViewModel model)
        {
            try
            {
                var product = await _context.TbSanphams.FindAsync(id);
                if (product == null) return false;

                product.Tensanpham = model.ProductName;
                product.Mota = model.Description;
                product.Dongia = model.Price;
                product.Soluong = model.Quantity;
                product.Hinhanh = model.ImageUrl;
                product.Madanhmuc = model.CategoryId;

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating product: {ProductId}", id);
                throw;
            }
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            try
            {
                var product = await _context.TbSanphams.FindAsync(id);
                if (product == null) return false;

                _context.TbSanphams.Remove(product);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting product: {ProductId}", id);
                throw;
            }
        }

        public async Task<CustomerListViewModel> GetCustomersAsync(int page = 1, int pageSize = 10, string search = "")
        {
            try
            {
                var query = _context.TbKhanhhangs.AsQueryable();

                if (!string.IsNullOrEmpty(search))
                {
                    query = query.Where(c => c.Hoten!.Contains(search) || 
                                           c.Email!.Contains(search) || 
                                           c.Taikhoan!.Contains(search));
                }

                var totalCount = await query.CountAsync();

                var customers = await query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(c => new CustomerViewModel
                    {
                        CustomerId = c.Makhachhang,
                        FullName = c.Hoten ?? "",
                        Email = c.Email ?? "",
                        Username = c.Taikhoan ?? "",
                        Gender = c.Gioitinh ?? "",
                        Address = c.Diachi ?? "",
                        BirthDate = c.Ngaysinh
                    })
                    .ToListAsync();

                return new CustomerListViewModel
                {
                    Customers = customers,
                    TotalCount = totalCount,
                    PageNumber = page,
                    PageSize = pageSize,
                    SearchKeyword = search
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting customers list");
                throw;
            }
        }

        public async Task<CustomerDetailViewModel?> GetCustomerAsync(decimal id)
        {
            try
            {
                var customer = await _context.TbKhanhhangs
                    .FirstOrDefaultAsync(c => c.Makhachhang == id);

                if (customer == null) return null;

                var orders = await _context.TbHoadons
                    .Where(h => h.Makhachhang == id)
                    .OrderByDescending(h => h.Ngay)
                    .Take(10)
                    .Select(h => new OrderSummaryViewModel
                    {
                        OrderId = h.Mahoadon,
                        OrderDate = h.Ngay ?? DateTime.Now,
                        TotalAmount = h.Tongtien ?? 0,
                        Status = "Completed"
                    })
                    .ToListAsync();

                var stats = new CustomerStatisticsViewModel
                {
                    TotalOrders = orders.Count,
                    TotalSpent = orders.Sum(o => o.TotalAmount),
                    AverageOrderValue = orders.Any() ? orders.Average(o => o.TotalAmount) : 0,
                    LastOrderDate = orders.FirstOrDefault()?.OrderDate
                };

                return new CustomerDetailViewModel
                {
                    Customer = new CustomerViewModel
                    {
                        CustomerId = customer.Makhachhang,
                        FullName = customer.Hoten ?? "",
                        Email = customer.Email ?? "",
                        Username = customer.Taikhoan ?? "",
                        Gender = customer.Gioitinh ?? "",
                        Address = customer.Diachi ?? "",
                        BirthDate = customer.Ngaysinh
                    },
                    RecentOrders = orders,
                    Statistics = stats
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting customer: {CustomerId}", id);
                throw;
            }
        }

        public async Task<bool> DeleteCustomerAsync(decimal id)
        {
            try
            {
                var customer = await _context.TbKhanhhangs.FindAsync(id);
                if (customer == null) return false;

                _context.TbKhanhhangs.Remove(customer);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting customer: {CustomerId}", id);
                throw;
            }
        }

        public async Task<OrderListViewModel> GetOrdersAsync(int page = 1, int pageSize = 10, string search = "", string status = "")
        {
            try
            {
                var query = _context.TbHoadons
                    .Include(h => h.MakhachhangNavigation)
                    .AsQueryable();

                if (!string.IsNullOrEmpty(search))
                {
                    query = query.Where(h => h.MakhachhangNavigation!.Hoten!.Contains(search) ||
                                           h.Mahoadon.ToString().Contains(search));
                }

                var totalCount = await query.CountAsync();

                var orders = await query
                    .OrderByDescending(h => h.Ngay)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(h => new OrderViewModel
                    {
                        OrderId = h.Mahoadon,
                        CustomerId = h.Makhachhang ?? 0,
                        CustomerName = h.MakhachhangNavigation!.Hoten ?? "",
                        CustomerEmail = h.MakhachhangNavigation.Email ?? "",
                        OrderDate = h.Ngay ?? DateTime.Now,
                        TotalAmount = h.Tongtien ?? 0,
                        Status = "Completed"
                    })
                    .ToListAsync();

                return new OrderListViewModel
                {
                    Orders = orders,
                    TotalCount = totalCount,
                    PageNumber = page,
                    PageSize = pageSize,
                    SearchKeyword = search,
                    StatusFilter = status
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting orders list");
                throw;
            }
        }

        public async Task<OrderDetailViewModel?> GetOrderAsync(int id)
        {
            try
            {
                var order = await _context.TbHoadons
                    .Include(h => h.MakhachhangNavigation)
                    .Include(h => h.TbChitiethoadons)
                        .ThenInclude(ct => ct.MasanphamNavigation)
                    .FirstOrDefaultAsync(h => h.Mahoadon == id);

                if (order == null) return null;

                var orderViewModel = new OrderViewModel
                {
                    OrderId = order.Mahoadon,
                    CustomerId = order.Makhachhang ?? 0,
                    CustomerName = order.MakhachhangNavigation?.Hoten ?? "",
                    CustomerEmail = order.MakhachhangNavigation?.Email ?? "",
                    OrderDate = order.Ngay ?? DateTime.Now,
                    TotalAmount = order.Tongtien ?? 0,
                    Status = "Completed",
                    Items = order.TbChitiethoadons.Select(ct => new OrderItemViewModel
                    {
                        ItemId = ct.Machitiet,
                        ProductId = ct.Masanpham ?? 0,
                        ProductName = ct.MasanphamNavigation?.Tensanpham ?? "",
                        UnitPrice = ct.Dongia ?? 0,
                        Quantity = ct.Soluong ?? 0,
                        TotalPrice = (ct.Soluong ?? 0) * (ct.Dongia ?? 0)
                    }).ToList()
                };

                return new OrderDetailViewModel
                {
                    Order = orderViewModel,
                    Statistics = new OrderStatisticsViewModel
                    {
                        TotalItems = orderViewModel.Items.Count,
                        SubTotal = orderViewModel.TotalAmount,
                        FinalTotal = orderViewModel.TotalAmount
                    }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting order: {OrderId}", id);
                throw;
            }
        }

        public async Task<bool> UpdateOrderStatusAsync(int id, string status)
        {
            try
            {
                var order = await _context.TbHoadons.FindAsync(id);
                if (order == null) return false;

                // In a real application, you would have a Status field
                // order.Status = status;
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating order status: {OrderId}", id);
                throw;
            }
        }

        public async Task<bool> DeleteOrderAsync(int id)
        {
            try
            {
                var order = await _context.TbHoadons
                    .Include(h => h.TbChitiethoadons)
                    .FirstOrDefaultAsync(h => h.Mahoadon == id);

                if (order == null) return false;

                _context.TbChitiethoadons.RemoveRange(order.TbChitiethoadons);
                _context.TbHoadons.Remove(order);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting order: {OrderId}", id);
                throw;
            }
        }

        public async Task<List<CategorySelectItem>> GetCategoriesAsync()
        {
            try
            {
                return await _context.TbDanhmucs
                    .Select(c => new CategorySelectItem
                    {
                        Id = c.Madanhmuc,
                        Name = c.Tendanhmuc ?? "",
                        Description = c.Mota ?? ""
                    })
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting categories");
                throw;
            }
        }

        public async Task<bool> CreateCategoryAsync(string name, string description)
        {
            try
            {
                var category = new TbDanhmuc
                {
                    Tendanhmuc = name,
                    Mota = description
                };

                _context.TbDanhmucs.Add(category);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating category: {CategoryName}", name);
                throw;
            }
        }

        public async Task<bool> UpdateCategoryAsync(int id, string name, string description)
        {
            try
            {
                var category = await _context.TbDanhmucs.FindAsync(id);
                if (category == null) return false;

                category.Tendanhmuc = name;
                category.Mota = description;

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating category: {CategoryId}", id);
                throw;
            }
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            try
            {
                var category = await _context.TbDanhmucs.FindAsync(id);
                if (category == null) return false;

                _context.TbDanhmucs.Remove(category);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting category: {CategoryId}", id);
                throw;
            }
        }

        public async Task<AdminStatisticsViewModel> GetStatisticsAsync()
        {
            try
            {
                var stats = new AdminStatisticsViewModel
                {
                    TotalProducts = await _context.TbSanphams.CountAsync(),
                    TotalCustomers = await _context.TbKhanhhangs.CountAsync(),
                    TotalOrders = await _context.TbHoadons.CountAsync(),
                    TotalRevenue = await _context.TbHoadons.SumAsync(h => h.Tongtien ?? 0),
                    LowStockProducts = await _context.TbSanphams.CountAsync(p => p.Soluong < 10),
                    TodayRevenue = await _context.TbHoadons
                        .Where(h => h.Ngay!.Value.Date == DateTime.Today)
                        .SumAsync(h => h.Tongtien ?? 0),
                    TodayOrders = await _context.TbHoadons
                        .CountAsync(h => h.Ngay!.Value.Date == DateTime.Today)
                };

                return stats;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting admin statistics");
                throw;
            }
        }
    }
}