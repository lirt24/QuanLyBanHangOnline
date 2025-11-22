using QLBH_OnlineAPI.Models;
using QLBH_OnlineAPI.Models.DTOs;

namespace QLBH_OnlineAPI.Services
{
    public interface IProductApiService
    {
        Task<IEnumerable<TbSanpham>> GetAllProductsAsync();
        Task<TbSanpham?> GetProductByIdAsync(int id);
        Task<IEnumerable<TbSanpham>> GetProductsByCategoryAsync(int categoryId);
        Task<TbSanpham> CreateProductAsync(TbSanpham product);
        Task<bool> UpdateProductAsync(int id, TbSanpham product);
        Task<bool> DeleteProductAsync(int id);
        Task<IEnumerable<TbSanpham>> SearchProductsAsync(string keyword);
    }
}