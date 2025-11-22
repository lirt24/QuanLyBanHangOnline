using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLBH_OnlineAPI.Models;
using QLBH_OnlineAPI.Models.DTOs;
using QLBH_OnlineAPI.Services;
using System.Security.Claims;

namespace QLBH_OnlineAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly DbQuanlybanhangContext _context;
        private readonly IAuthService _authService;

        public AuthController(DbQuanlybanhangContext context, IAuthService authService)
        {
            _context = context;
            _authService = authService;
        }

        // POST: api/Auth/Login
        [HttpPost("Login")]
        public async Task<ActionResult> Login([FromBody] LoginRequest request)
        {
            // Kiểm tra đăng nhập từ bảng PARTY (Admin/User)
            var user = await _context.Parties
                .Include(p => p.Person)
                .Include(p => p.GroupUserRelationshipUsers)
                    .ThenInclude(g => g.IdGroupNavigation)
                .FirstOrDefaultAsync(p => p.Username == request.Username 
                    && p.Password == request.Password);

            if (user != null)
            {
                // Lấy role từ GroupUser, nếu username là "admin" thì set role là "Admin"
                var role = user.GroupUserRelationshipUsers
                    .FirstOrDefault()?.IdGroupNavigation?.GroupName ?? "User";
                
                // Nếu username là admin thì luôn set role là Admin
                if (user.Username?.ToLower() == "admin")
                {
                    role = "Admin";
                }

                var token = _authService.GenerateJwtToken(
                    user.Username ?? "", 
                    role, 
                    user.PartyId);

                return Ok(new
                {
                    message = "Đăng nhập thành công",
                    token,
                    user = new
                    {
                        userId = user.PartyId,
                        username = user.Username,
                        fullName = user.Person?.CurrentFirstName + " " + user.Person?.CurrentLastName,
                        role,
                        type = role == "Admin" ? "Admin" : "User"
                    }
                });
            }

            // Kiểm tra đăng nhập từ bảng KHACHHANG (Customer)
            var khachHang = await _context.TbKhanhhangs
                .FirstOrDefaultAsync(k => k.Taikhoan == request.Username 
                    && k.Matkhau == request.Password);

            if (khachHang != null)
            {
                var token = _authService.GenerateJwtToken(
                    khachHang.Taikhoan ?? "", 
                    "Customer", 
                    khachHang.Makhachhang);

                return Ok(new
                {
                    message = "Đăng nhập thành công",
                    token,
                    user = new
                    {
                        userId = khachHang.Makhachhang,
                        username = khachHang.Taikhoan,
                        fullName = khachHang.Hoten,
                        email = khachHang.Email,
                        role = "Customer",
                        type = "Customer"
                    }
                });
            }

            return Unauthorized(new { message = "Tên đăng nhập hoặc mật khẩu không đúng" });
        }

        // POST: api/Auth/Register
        [HttpPost("Register")]
        public async Task<ActionResult> Register([FromBody] RegisterRequest request)
        {
            // Kiểm tra username đã tồn tại
            var existsInParty = await _context.Parties
                .AnyAsync(p => p.Username == request.Username);
            var existsInKhachHang = await _context.TbKhanhhangs
                .AnyAsync(k => k.Taikhoan == request.Username);

            if (existsInParty || existsInKhachHang)
            {
                return BadRequest(new { message = "Tên đăng nhập đã tồn tại" });
            }

            // Tạo khách hàng mới
            var khachHang = new TbKhanhhang
            {
                Taikhoan = request.Username,
                Matkhau = request.Password,
                Hoten = request.FullName,
                Email = request.Email,
                Gioitinh = request.Gender,
                Diachi = request.Address
            };

            _context.TbKhanhhangs.Add(khachHang);
            await _context.SaveChangesAsync();

            var token = _authService.GenerateJwtToken(
                khachHang.Taikhoan ?? "", 
                "Customer", 
                khachHang.Makhachhang);

            return Ok(new
            {
                message = "Đăng ký thành công",
                token,
                user = new
                {
                    userId = khachHang.Makhachhang,
                    username = khachHang.Taikhoan,
                    fullName = khachHang.Hoten,
                    email = khachHang.Email,
                    role = "Customer"
                }
            });
        }

        // POST: api/Auth/CreateAdmin - Tạo tài khoản admin nhanh (chỉ dùng khi development)
        [HttpPost("CreateAdmin")]
        public async Task<ActionResult> CreateAdmin()
        {
            try
            {
                // Kiểm tra xem đã có admin chưa
                var existingAdmin = await _context.TbKhanhhangs
                    .FirstOrDefaultAsync(k => k.Taikhoan == "admin");

                if (existingAdmin != null)
                {
                    return Ok(new { message = "Tài khoản admin đã tồn tại", username = "admin", password = "123456" });
                }

                // Tạo tài khoản admin mới
                var admin = new TbKhanhhang
                {
                    Taikhoan = "admin",
                    Matkhau = "123456",
                    Hoten = "Administrator",
                    Email = "admin@example.com",
                    Gioitinh = "Nam",
                    Diachi = "Admin Address"
                };

                _context.TbKhanhhangs.Add(admin);
                await _context.SaveChangesAsync();

                return Ok(new 
                { 
                    message = "Đã tạo tài khoản admin thành công!", 
                    username = "admin", 
                    password = "123456",
                    note = "Bây giờ bạn có thể đăng nhập với admin/123456"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Lỗi tạo tài khoản admin", error = ex.Message });
            }
        }

        // GET: api/Auth/Profile
        [Authorize]
        [HttpGet("Profile")]
        public async Task<ActionResult> GetProfile()
        {
            var username = User.Identity?.Name;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;

            if (role == "Customer")
            {
                var khachHang = await _context.TbKhanhhangs
                    .FirstOrDefaultAsync(k => k.Taikhoan == username);

                if (khachHang == null)
                    return NotFound(new { message = "Không tìm thấy thông tin người dùng" });

                return Ok(new
                {
                    userId = khachHang.Makhachhang,
                    username = khachHang.Taikhoan,
                    fullName = khachHang.Hoten,
                    email = khachHang.Email,
                    address = khachHang.Diachi,
                    gender = khachHang.Gioitinh,
                    birthDate = khachHang.Ngaysinh,
                    role
                });
            }
            else
            {
                var user = await _context.Parties
                    .Include(p => p.Person)
                    .FirstOrDefaultAsync(p => p.Username == username);

                if (user == null)
                    return NotFound(new { message = "Không tìm thấy thông tin người dùng" });

                return Ok(new
                {
                    userId = user.PartyId,
                    username = user.Username,
                    fullName = user.Person?.CurrentFirstName + " " + user.Person?.CurrentLastName,
                    email = user.Person?.CurrentEmail,
                    phone = user.Person?.CurrentPhoneNumber,
                    role
                });
            }
        }
    }
}
