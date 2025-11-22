using QLBH_OnlineAPI.Models;
using QLBH_OnlineAPI.Models.DTOs;

namespace QLBH_OnlineAPI.Services
{
    public interface IOrderApiService
    {
        Task<IEnumerable<TbHoadon>> GetAllOrdersAsync();
        Task<TbHoadon?> GetOrderByIdAsync(int id);
        Task<IEnumerable<TbHoadon>> GetOrdersByCustomerAsync(decimal customerId);
        Task<TbHoadon> CreateOrderAsync(CreateOrderRequest request);
        Task<bool> UpdateOrderStatusAsync(int orderId, string status);
        Task<bool> DeleteOrderAsync(int id);
        Task<IEnumerable<TbChitiethoadon>> GetOrderDetailsAsync(int orderId);
        Task<decimal> GetTotalRevenueAsync();
        Task<IEnumerable<TbHoadon>> GetOrdersByDateRangeAsync(DateTime fromDate, DateTime toDate);
    }

    public class CreateOrderRequest
    {
        public decimal Makhachhang { get; set; }
        public List<OrderDetailRequest> ChiTietHoaDon { get; set; } = new();
    }

    public class OrderDetailRequest
    {
        public int Masanpham { get; set; }
        public decimal Soluong { get; set; }
        public decimal Dongia { get; set; }
    }
}