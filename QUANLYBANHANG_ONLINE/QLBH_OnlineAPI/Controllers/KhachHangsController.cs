using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLBH_OnlineAPI.Models;
using QLBH_OnlineAPI.Models.DTOs;

namespace QLBH_OnlineAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KhachHangsController : ControllerBase
    {
        private readonly DbQuanlybanhangContext _context;

        public KhachHangsController(DbQuanlybanhangContext context)
        {
            _context = context;
        }

        // GET: api/KhachHangs
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TbKhanhhang>>> GetKhachHangs()
        {
            return await _context.TbKhanhhangs.ToListAsync();
        }

        // GET: api/KhachHangs/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TbKhanhhang>> GetKhachHang(decimal id)
        {
            var khachHang = await _context.TbKhanhhangs.FindAsync(id);

            if (khachHang == null)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng" });
            }

            return Ok(khachHang);
        }

        // POST: api/KhachHangs/DangKy
        [HttpPost("DangKy")]
        public async Task<ActionResult<TbKhanhhang>> DangKyKhachHang([FromBody] TbKhanhhang khachHang)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Kiểm tra tài khoản đã tồn tại
            var exists = await _context.TbKhanhhangs
                .AnyAsync(k => k.Taikhoan == khachHang.Taikhoan);

            if (exists)
            {
                return BadRequest(new { message = "Tài khoản đã tồn tại" });
            }

            _context.TbKhanhhangs.Add(khachHang);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetKhachHang), 
                new { id = khachHang.Makhachhang }, khachHang);
        }

        // POST: api/KhachHangs/DangNhap
        [HttpPost("DangNhap")]
        public async Task<ActionResult> DangNhap([FromBody] KhachHangLoginRequest request)
        {
            var khachHang = await _context.TbKhanhhangs
                .FirstOrDefaultAsync(k => k.Taikhoan == request.Taikhoan 
                    && k.Matkhau == request.Matkhau);

            if (khachHang == null)
            {
                return Unauthorized(new { message = "Tài khoản hoặc mật khẩu không đúng" });
            }

            return Ok(new { 
                message = "Đăng nhập thành công",
                khachHang = new {
                    khachHang.Makhachhang,
                    khachHang.Hoten,
                    khachHang.Email,
                    khachHang.Taikhoan
                }
            });
        }

        // PUT: api/KhachHangs/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutKhachHang(decimal id, [FromBody] TbKhanhhang khachHang)
        {
            if (id != khachHang.Makhachhang)
            {
                return BadRequest(new { message = "ID không khớp" });
            }

            _context.Entry(khachHang).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.TbKhanhhangs.AnyAsync(e => e.Makhachhang == id))
                {
                    return NotFound();
                }
                throw;
            }

            return NoContent();
        }

        // DELETE: api/KhachHangs/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteKhachHang(decimal id)
        {
            var khachHang = await _context.TbKhanhhangs.FindAsync(id);
            if (khachHang == null)
            {
                return NotFound();
            }

            _context.TbKhanhhangs.Remove(khachHang);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
