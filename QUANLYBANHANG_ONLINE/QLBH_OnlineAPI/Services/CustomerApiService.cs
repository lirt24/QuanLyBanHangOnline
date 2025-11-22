using Microsoft.EntityFrameworkCore;
using QLBH_OnlineAPI.Models;
using QLBH_OnlineAPI.Models.DTOs;

namespace QLBH_OnlineAPI.Services
{
    public class CustomerApiService : ICustomerApiService
    {
        private readonly DbQuanlybanhangContext _context;
        private readonly ILogger<CustomerApiService> _logger;

        public CustomerApiService(DbQuanlybanhangContext context, ILogger<CustomerApiService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<TbKhanhhang>> GetAllCustomersAsync()
        {
            try
            {
                return await _context.TbKhanhhangs
                    .OrderBy(k => k.Hoten)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all customers");
                throw;
            }
        }

        public async Task<TbKhanhhang?> GetCustomerByIdAsync(decimal id)
        {
            try
            {
                return await _context.TbKhanhhangs
                    .FirstOrDefaultAsync(k => k.Makhachhang == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting customer by id: {CustomerId}", id);
                throw;
            }
        }

        public async Task<TbKhanhhang?> GetCustomerByUsernameAsync(string username)
        {
            try
            {
                return await _context.TbKhanhhangs
                    .FirstOrDefaultAsync(k => k.Taikhoan == username);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting customer by username: {Username}", username);
                throw;
            }
        }

        public async Task<TbKhanhhang> CreateCustomerAsync(KhachHangRegisterRequest request)
        {
            try
            {
                // Kiểm tra username đã tồn tại
                var existingCustomer = await GetCustomerByUsernameAsync(request.Taikhoan);
                if (existingCustomer != null)
                {
                    throw new InvalidOperationException("Tài khoản đã tồn tại");
                }

                var customer = new TbKhanhhang
                {
                    Taikhoan = request.Taikhoan,
                    Matkhau = request.Matkhau, // Trong thực tế nên hash password
                    Hoten = request.Hoten,
                    Email = request.Email,
                    Gioitinh = request.Gioitinh,
                    Diachi = request.Diachi,
                    Ngaysinh = request.Ngaysinh
                };

                _context.TbKhanhhangs.Add(customer);
                await _context.SaveChangesAsync();
                return customer;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating customer: {Username}", request.Taikhoan);
                throw;
            }
        }

        public async Task<bool> UpdateCustomerAsync(decimal id, TbKhanhhang customer)
        {
            try
            {
                var existingCustomer = await _context.TbKhanhhangs.FindAsync(id);
                if (existingCustomer == null)
                    return false;

                existingCustomer.Hoten = customer.Hoten;
                existingCustomer.Email = customer.Email;
                existingCustomer.Gioitinh = customer.Gioitinh;
                existingCustomer.Diachi = customer.Diachi;
                existingCustomer.Ngaysinh = customer.Ngaysinh;

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating customer: {CustomerId}", id);
                throw;
            }
        }

        public async Task<bool> DeleteCustomerAsync(decimal id)
        {
            try
            {
                var customer = await _context.TbKhanhhangs.FindAsync(id);
                if (customer == null)
                    return false;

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

        public async Task<bool> ValidateLoginAsync(string username, string password)
        {
            try
            {
                var customer = await _context.TbKhanhhangs
                    .FirstOrDefaultAsync(k => k.Taikhoan == username && k.Matkhau == password);
                return customer != null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating login for username: {Username}", username);
                throw;
            }
        }

        public async Task<IEnumerable<TbKhanhhang>> SearchCustomersAsync(string keyword)
        {
            try
            {
                return await _context.TbKhanhhangs
                    .Where(k => k.Hoten!.Contains(keyword) || 
                               k.Email!.Contains(keyword) ||
                               k.Taikhoan!.Contains(keyword))
                    .OrderBy(k => k.Hoten)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching customers with keyword: {Keyword}", keyword);
                throw;
            }
        }
    }
}