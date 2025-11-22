using QLBH_OnlineAPI.Models;
using QLBH_OnlineAPI.Models.DTOs;

namespace QLBH_OnlineAPI.Services
{
    public interface ICustomerApiService
    {
        Task<IEnumerable<TbKhanhhang>> GetAllCustomersAsync();
        Task<TbKhanhhang?> GetCustomerByIdAsync(decimal id);
        Task<TbKhanhhang?> GetCustomerByUsernameAsync(string username);
        Task<TbKhanhhang> CreateCustomerAsync(KhachHangRegisterRequest request);
        Task<bool> UpdateCustomerAsync(decimal id, TbKhanhhang customer);
        Task<bool> DeleteCustomerAsync(decimal id);
        Task<bool> ValidateLoginAsync(string username, string password);
        Task<IEnumerable<TbKhanhhang>> SearchCustomersAsync(string keyword);
    }
}