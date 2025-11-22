using Microsoft.EntityFrameworkCore;
using QLBH_OnlineAPI.Models;
using QLBH_OnlineAPI.Models.DTOs;

namespace QLBH_OnlineAPI.Services
{
    public class OrderApiService : IOrderApiService
    {
        private readonly DbQuanlybanhangContext _context;
        private readonly ILogger<OrderApiService> _logger;

        public OrderApiService(DbQuanlybanhangContext context, ILogger<OrderApiService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<TbHoadon>> GetAllOrdersAsync()
        {
            try
            {
                return await _context.TbHoadons
                    .Include(h => h.MakhachhangNavigation)
                    .Include(h => h.TbChitiethoadons)
                        .ThenInclude(ct => ct.MasanphamNavigation)
                    .OrderByDescending(h => h.Ngay)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all orders");
                throw;
            }
        }

        public async Task<TbHoadon?> GetOrderByIdAsync(int id)
        {
            try
            {
                return await _context.TbHoadons
                    .Include(h => h.MakhachhangNavigation)
                    .Include(h => h.TbChitiethoadons)
                        .ThenInclude(ct => ct.MasanphamNavigation)
                    .FirstOrDefaultAsync(h => h.Mahoadon == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting order by id: {OrderId}", id);
                throw;
            }
        }

        public async Task<IEnumerable<TbHoadon>> GetOrdersByCustomerAsync(decimal customerId)
        {
            try
            {
                return await _context.TbHoadons
                    .Include(h => h.TbChitiethoadons)
                        .ThenInclude(ct => ct.MasanphamNavigation)
                    .Where(h => h.Makhachhang == customerId)
                    .OrderByDescending(h => h.Ngay)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting orders by customer: {CustomerId}", customerId);
                throw;
            }
        }

        public async Task<TbHoadon> CreateOrderAsync(CreateOrderRequest request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Tạo hóa đơn
                var hoaDon = new TbHoadon
                {
                    Makhachhang = request.Makhachhang,
                    Ngay = DateTime.Now,
                    Tongtien = 0 // Sẽ tính sau
                };

                _context.TbHoadons.Add(hoaDon);
                await _context.SaveChangesAsync();

                // Tạo chi tiết hóa đơn
                decimal tongTien = 0;
                foreach (var detail in request.ChiTietHoaDon)
                {
                    var chiTiet = new TbChitiethoadon
                    {
                        Mahoadon = hoaDon.Mahoadon,
                        Masanpham = detail.Masanpham,
                        Soluong = detail.Soluong,
                        Dongia = detail.Dongia
                    };

                    _context.TbChitiethoadons.Add(chiTiet);
                    tongTien += detail.Soluong * detail.Dongia;

                    // Cập nhật số lượng sản phẩm
                    var sanPham = await _context.TbSanphams.FindAsync(detail.Masanpham);
                    if (sanPham != null)
                    {
                        sanPham.Soluong -= detail.Soluong;
                    }
                }

                // Cập nhật tổng tiền
                hoaDon.Tongtien = tongTien;
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                // Reload để lấy đầy đủ thông tin
                return await GetOrderByIdAsync(hoaDon.Mahoadon) ?? hoaDon;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error creating order for customer: {CustomerId}", request.Makhachhang);
                throw;
            }
        }

        public async Task<bool> UpdateOrderStatusAsync(int orderId, string status)
        {
            try
            {
                var order = await _context.TbHoadons.FindAsync(orderId);
                if (order == null)
                    return false;

                // Trong thực tế, bạn có thể thêm trường Status vào TbHoadon
                // order.Status = status;
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating order status: {OrderId}", orderId);
                throw;
            }
        }

        public async Task<bool> DeleteOrderAsync(int id)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var order = await _context.TbHoadons
                    .Include(h => h.TbChitiethoadons)
                    .FirstOrDefaultAsync(h => h.Mahoadon == id);

                if (order == null)
                    return false;

                // Xóa chi tiết hóa đơn trước
                _context.TbChitiethoadons.RemoveRange(order.TbChitiethoadons);
                
                // Xóa hóa đơn
                _context.TbHoadons.Remove(order);
                
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error deleting order: {OrderId}", id);
                throw;
            }
        }

        public async Task<IEnumerable<TbChitiethoadon>> GetOrderDetailsAsync(int orderId)
        {
            try
            {
                return await _context.TbChitiethoadons
                    .Include(ct => ct.MasanphamNavigation)
                    .Where(ct => ct.Mahoadon == orderId)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting order details: {OrderId}", orderId);
                throw;
            }
        }

        public async Task<decimal> GetTotalRevenueAsync()
        {
            try
            {
                return await _context.TbHoadons
                    .SumAsync(h => h.Tongtien ?? 0);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting total revenue");
                throw;
            }
        }

        public async Task<IEnumerable<TbHoadon>> GetOrdersByDateRangeAsync(DateTime fromDate, DateTime toDate)
        {
            try
            {
                return await _context.TbHoadons
                    .Include(h => h.MakhachhangNavigation)
                    .Include(h => h.TbChitiethoadons)
                    .Where(h => h.Ngay >= fromDate && h.Ngay <= toDate)
                    .OrderByDescending(h => h.Ngay)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting orders by date range: {FromDate} - {ToDate}", fromDate, toDate);
                throw;
            }
        }
    }
}