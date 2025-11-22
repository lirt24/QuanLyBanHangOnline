using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QLBH_OnlineAPI.Models.ViewModels;
using QLBH_OnlineAPI.Services;

namespace QLBH_OnlineAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminApiService _adminService;
        private readonly ILogger<AdminController> _logger;

        public AdminController(IAdminApiService adminService, ILogger<AdminController> logger)
        {
            _adminService = adminService;
            _logger = logger;
        }

        // GET: api/Admin/Dashboard
        [HttpGet("Dashboard")]
        public async Task<ActionResult<DashboardViewModel>> GetDashboard()
        {
            try
            {
                var dashboard = await _adminService.GetDashboardAsync();
                return Ok(dashboard);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting dashboard data");
                return StatusCode(500, new { message = "Lỗi server khi lấy dữ liệu dashboard" });
            }
        }

        // GET: api/Admin/Statistics
        [HttpGet("Statistics")]
        public async Task<ActionResult<AdminStatisticsViewModel>> GetStatistics()
        {
            try
            {
                var stats = await _adminService.GetStatisticsAsync();
                return Ok(stats);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting admin statistics");
                return StatusCode(500, new { message = "Lỗi server khi lấy thống kê" });
            }
        }

        // GET: api/Admin/Products
        [HttpGet("Products")]
        public async Task<ActionResult<ProductListViewModel>> GetProducts(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string search = "",
            [FromQuery] int? categoryId = null)
        {
            try
            {
                var products = await _adminService.GetProductsAsync(page, pageSize, search, categoryId);
                return Ok(products);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting products for admin");
                return StatusCode(500, new { message = "Lỗi server khi lấy danh sách sản phẩm" });
            }
        }

        // GET: api/Admin/Products/{id}
        [HttpGet("Products/{id}")]
        public async Task<ActionResult<ProductViewModel>> GetProduct(int id)
        {
            try
            {
                var product = await _adminService.GetProductAsync(id);
                if (product == null)
                {
                    return NotFound(new { message = "Không tìm thấy sản phẩm" });
                }
                return Ok(product);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting product {ProductId} for admin", id);
                return StatusCode(500, new { message = "Lỗi server khi lấy thông tin sản phẩm" });
            }
        }

        // POST: api/Admin/Products
        [HttpPost("Products")]
        public async Task<ActionResult<ProductViewModel>> CreateProduct([FromBody] CreateProductViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var product = await _adminService.CreateProductAsync(model);
                return CreatedAtAction(nameof(GetProduct), new { id = product.ProductId }, product);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating product: {ProductName}", model.ProductName);
                return StatusCode(500, new { message = "Lỗi server khi tạo sản phẩm" });
            }
        }

        // PUT: api/Admin/Products/{id}
        [HttpPut("Products/{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] ProductViewModel model)
        {
            try
            {
                if (id != model.ProductId)
                {
                    return BadRequest(new { message = "ID không khớp" });
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var success = await _adminService.UpdateProductAsync(id, model);
                if (!success)
                {
                    return NotFound(new { message = "Không tìm thấy sản phẩm để cập nhật" });
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating product {ProductId}", id);
                return StatusCode(500, new { message = "Lỗi server khi cập nhật sản phẩm" });
            }
        }

        // DELETE: api/Admin/Products/{id}
        [HttpDelete("Products/{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            try
            {
                var success = await _adminService.DeleteProductAsync(id);
                if (!success)
                {
                    return NotFound(new { message = "Không tìm thấy sản phẩm để xóa" });
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting product {ProductId}", id);
                return StatusCode(500, new { message = "Lỗi server khi xóa sản phẩm" });
            }
        }

        // GET: api/Admin/Customers
        [HttpGet("Customers")]
        public async Task<ActionResult<CustomerListViewModel>> GetCustomers(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string search = "")
        {
            try
            {
                var customers = await _adminService.GetCustomersAsync(page, pageSize, search);
                return Ok(customers);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting customers for admin");
                return StatusCode(500, new { message = "Lỗi server khi lấy danh sách khách hàng" });
            }
        }

        // GET: api/Admin/Customers/{id}
        [HttpGet("Customers/{id}")]
        public async Task<ActionResult<CustomerDetailViewModel>> GetCustomer(decimal id)
        {
            try
            {
                var customer = await _adminService.GetCustomerAsync(id);
                if (customer == null)
                {
                    return NotFound(new { message = "Không tìm thấy khách hàng" });
                }
                return Ok(customer);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting customer {CustomerId} for admin", id);
                return StatusCode(500, new { message = "Lỗi server khi lấy thông tin khách hàng" });
            }
        }

        // DELETE: api/Admin/Customers/{id}
        [HttpDelete("Customers/{id}")]
        public async Task<IActionResult> DeleteCustomer(decimal id)
        {
            try
            {
                var success = await _adminService.DeleteCustomerAsync(id);
                if (!success)
                {
                    return NotFound(new { message = "Không tìm thấy khách hàng để xóa" });
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting customer {CustomerId}", id);
                return StatusCode(500, new { message = "Lỗi server khi xóa khách hàng" });
            }
        }

        // GET: api/Admin/Orders
        [HttpGet("Orders")]
        public async Task<ActionResult<OrderListViewModel>> GetOrders(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string search = "",
            [FromQuery] string status = "")
        {
            try
            {
                var orders = await _adminService.GetOrdersAsync(page, pageSize, search, status);
                return Ok(orders);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting orders for admin");
                return StatusCode(500, new { message = "Lỗi server khi lấy danh sách đơn hàng" });
            }
        }

        // GET: api/Admin/Orders/{id}
        [HttpGet("Orders/{id}")]
        public async Task<ActionResult<OrderDetailViewModel>> GetOrder(int id)
        {
            try
            {
                var order = await _adminService.GetOrderAsync(id);
                if (order == null)
                {
                    return NotFound(new { message = "Không tìm thấy đơn hàng" });
                }
                return Ok(order);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting order {OrderId} for admin", id);
                return StatusCode(500, new { message = "Lỗi server khi lấy thông tin đơn hàng" });
            }
        }

        // PUT: api/Admin/Orders/{id}/Status
        [HttpPut("Orders/{id}/Status")]
        public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] UpdateOrderStatusRequest request)
        {
            try
            {
                var success = await _adminService.UpdateOrderStatusAsync(id, request.Status);
                if (!success)
                {
                    return NotFound(new { message = "Không tìm thấy đơn hàng để cập nhật" });
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating order status {OrderId}", id);
                return StatusCode(500, new { message = "Lỗi server khi cập nhật trạng thái đơn hàng" });
            }
        }

        // DELETE: api/Admin/Orders/{id}
        [HttpDelete("Orders/{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            try
            {
                var success = await _adminService.DeleteOrderAsync(id);
                if (!success)
                {
                    return NotFound(new { message = "Không tìm thấy đơn hàng để xóa" });
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting order {OrderId}", id);
                return StatusCode(500, new { message = "Lỗi server khi xóa đơn hàng" });
            }
        }

        // GET: api/Admin/Categories
        [HttpGet("Categories")]
        public async Task<ActionResult<List<CategorySelectItem>>> GetCategories()
        {
            try
            {
                var categories = await _adminService.GetCategoriesAsync();
                return Ok(categories);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting categories for admin");
                return StatusCode(500, new { message = "Lỗi server khi lấy danh sách danh mục" });
            }
        }

        // POST: api/Admin/Categories
        [HttpPost("Categories")]
        public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var success = await _adminService.CreateCategoryAsync(request.Name, request.Description);
                if (success)
                {
                    return Ok(new { message = "Tạo danh mục thành công" });
                }

                return BadRequest(new { message = "Không thể tạo danh mục" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating category: {CategoryName}", request.Name);
                return StatusCode(500, new { message = "Lỗi server khi tạo danh mục" });
            }
        }

        // PUT: api/Admin/Categories/{id}
        [HttpPut("Categories/{id}")]
        public async Task<IActionResult> UpdateCategory(int id, [FromBody] UpdateCategoryRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var success = await _adminService.UpdateCategoryAsync(id, request.Name, request.Description);
                if (!success)
                {
                    return NotFound(new { message = "Không tìm thấy danh mục để cập nhật" });
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating category {CategoryId}", id);
                return StatusCode(500, new { message = "Lỗi server khi cập nhật danh mục" });
            }
        }

        // DELETE: api/Admin/Categories/{id}
        [HttpDelete("Categories/{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            try
            {
                var success = await _adminService.DeleteCategoryAsync(id);
                if (!success)
                {
                    return NotFound(new { message = "Không tìm thấy danh mục để xóa" });
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting category {CategoryId}", id);
                return StatusCode(500, new { message = "Lỗi server khi xóa danh mục" });
            }
        }
    }

    // Request DTOs
    public class UpdateOrderStatusRequest
    {
        public string Status { get; set; } = string.Empty;
    }

    public class CreateCategoryRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

    public class UpdateCategoryRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}