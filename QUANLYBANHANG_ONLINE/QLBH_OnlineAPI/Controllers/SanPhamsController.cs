using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLBH_OnlineAPI.Models;
using QLBH_OnlineAPI.Services;

namespace QLBH_OnlineAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SanPhamsController : ControllerBase
    {
        private readonly IProductApiService _productService;
        private readonly ILogger<SanPhamsController> _logger;

        public SanPhamsController(IProductApiService productService, ILogger<SanPhamsController> logger)
        {
            _productService = productService;
            _logger = logger;
        }

        // --- (R)EAD: Lấy tất cả sản phẩm ---
        // GET: api/SanPhams
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TbSanpham>>> GetSanPhams()
        {
            try
            {
                var products = await _productService.GetAllProductsAsync();
                return Ok(products);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all products");
                return StatusCode(500, new { message = "Lỗi server khi lấy danh sách sản phẩm" });
            }
        }

        // --- (R)EAD: Lấy 1 sản phẩm theo ID ---
        // GET: api/SanPhams/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TbSanpham>> GetChiTietSanPham(int id)
        {
            try
            {
                var sanPham = await _productService.GetProductByIdAsync(id);
                if (sanPham == null)
                {
                    return NotFound(new { message = "Không tìm thấy sản phẩm" });
                }
                return Ok(sanPham);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting product by id: {ProductId}", id);
                return StatusCode(500, new { message = "Lỗi server khi lấy thông tin sản phẩm" });
            }
        }

        // --- (R)EAD: Lấy sản phẩm theo danh mục ---
        // GET: api/SanPhams/TheoDanhMuc/1
        [HttpGet("TheoDanhMuc/{madanhmuc}")]
        public async Task<ActionResult<IEnumerable<TbSanpham>>> GetSanPhamsTheoDanhMuc(int madanhmuc)
        {
            try
            {
                var sanPhams = await _productService.GetProductsByCategoryAsync(madanhmuc);
                if (!sanPhams.Any())
                {
                    return NotFound(new { message = "Không tìm thấy sản phẩm nào trong danh mục này" });
                }
                return Ok(sanPhams);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting products by category: {CategoryId}", madanhmuc);
                return StatusCode(500, new { message = "Lỗi server khi lấy sản phẩm theo danh mục" });
            }
        }

        // --- (R)EAD: Tìm kiếm sản phẩm ---
        // GET: api/SanPhams/Search?keyword=laptop
        [HttpGet("Search")]
        public async Task<ActionResult<IEnumerable<TbSanpham>>> SearchProducts([FromQuery] string keyword)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(keyword))
                {
                    return BadRequest(new { message = "Từ khóa tìm kiếm không được để trống" });
                }

                var products = await _productService.SearchProductsAsync(keyword);
                return Ok(products);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching products with keyword: {Keyword}", keyword);
                return StatusCode(500, new { message = "Lỗi server khi tìm kiếm sản phẩm" });
            }
        }

        // --- (C)REATE: Tạo mới 1 sản phẩm ---
        // POST: api/SanPhams
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<TbSanpham>> PostSanPham([FromBody] TbSanpham tbSanpham)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var createdProduct = await _productService.CreateProductAsync(tbSanpham);
                return CreatedAtAction(nameof(GetChiTietSanPham), 
                    new { id = createdProduct.Masanpham }, createdProduct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating product: {ProductName}", tbSanpham.Tensanpham);
                return StatusCode(500, new { message = "Lỗi server khi tạo sản phẩm" });
            }
        }

        // --- (U)PDATE: Cập nhật 1 sản phẩm ---
        // PUT: api/SanPhams/5
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> PutSanPham(int id, [FromBody] TbSanpham tbSanpham)
        {
            try
            {
                if (id != tbSanpham.Masanpham)
                {
                    return BadRequest(new { message = "ID không khớp" });
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var success = await _productService.UpdateProductAsync(id, tbSanpham);
                if (!success)
                {
                    return NotFound(new { message = "Không tìm thấy sản phẩm để cập nhật" });
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating product: {ProductId}", id);
                return StatusCode(500, new { message = "Lỗi server khi cập nhật sản phẩm" });
            }
        }

        // --- (D)ELETE: Xóa 1 sản phẩm ---
        // DELETE: api/SanPhams/5
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSanPham(int id)
        {
            try
            {
                var success = await _productService.DeleteProductAsync(id);
                if (!success)
                {
                    return NotFound(new { message = "Không tìm thấy sản phẩm để xóa" });
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting product: {ProductId}", id);
                return StatusCode(500, new { message = "Lỗi server khi xóa sản phẩm" });
            }
        }
    }
}