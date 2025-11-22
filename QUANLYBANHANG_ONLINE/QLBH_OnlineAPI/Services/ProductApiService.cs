using Microsoft.EntityFrameworkCore;
using QLBH_OnlineAPI.Models;
using QLBH_OnlineAPI.Models.DTOs;

namespace QLBH_OnlineAPI.Services
{
    public class ProductApiService : IProductApiService
    {
        private readonly DbQuanlybanhangContext _context;
        private readonly ILogger<ProductApiService> _logger;

        public ProductApiService(DbQuanlybanhangContext context, ILogger<ProductApiService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<TbSanpham>> GetAllProductsAsync()
        {
            try
            {
                return await _context.TbSanphams
                    .Include(s => s.MadanhmucNavigation)
                    .OrderBy(s => s.Tensanpham)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all products");
                throw;
            }
        }

        public async Task<TbSanpham?> GetProductByIdAsync(int id)
        {
            try
            {
                return await _context.TbSanphams
                    .Include(s => s.MadanhmucNavigation)
                    .FirstOrDefaultAsync(s => s.Masanpham == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting product by id: {ProductId}", id);
                throw;
            }
        }

        public async Task<IEnumerable<TbSanpham>> GetProductsByCategoryAsync(int categoryId)
        {
            try
            {
                return await _context.TbSanphams
                    .Include(s => s.MadanhmucNavigation)
                    .Where(s => s.Madanhmuc == categoryId)
                    .OrderBy(s => s.Tensanpham)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting products by category: {CategoryId}", categoryId);
                throw;
            }
        }

        public async Task<TbSanpham> CreateProductAsync(TbSanpham product)
        {
            try
            {
                _context.TbSanphams.Add(product);
                await _context.SaveChangesAsync();
                return product;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating product: {ProductName}", product.Tensanpham);
                throw;
            }
        }

        public async Task<bool> UpdateProductAsync(int id, TbSanpham product)
        {
            try
            {
                var existingProduct = await _context.TbSanphams.FindAsync(id);
                if (existingProduct == null)
                    return false;

                existingProduct.Tensanpham = product.Tensanpham;
                existingProduct.Dongia = product.Dongia;
                existingProduct.Soluong = product.Soluong;
                existingProduct.Hinhanh = product.Hinhanh;
                existingProduct.Mota = product.Mota;
                existingProduct.Madanhmuc = product.Madanhmuc;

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
                if (product == null)
                    return false;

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

        public async Task<IEnumerable<TbSanpham>> SearchProductsAsync(string keyword)
        {
            try
            {
                return await _context.TbSanphams
                    .Include(s => s.MadanhmucNavigation)
                    .Where(s => s.Tensanpham!.Contains(keyword) || 
                               s.Mota!.Contains(keyword))
                    .OrderBy(s => s.Tensanpham)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching products with keyword: {Keyword}", keyword);
                throw;
            }
        }
    }
}