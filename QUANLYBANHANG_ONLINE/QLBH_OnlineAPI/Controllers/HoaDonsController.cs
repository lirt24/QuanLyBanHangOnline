using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLBH_OnlineAPI.Models;

namespace QLBH_OnlineAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HoaDonsController : ControllerBase
    {
        private readonly DbQuanlybanhangContext _context;

        public HoaDonsController(DbQuanlybanhangContext context)
        {
            _context = context;
        }

        // GET: api/HoaDons
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TbHoadon>>> GetHoaDons()
        {
            return await _context.TbHoadons
                .Include(h => h.MakhachhangNavigation)
                .Include(h => h.TbChitiethoadons)
                    .ThenInclude(ct => ct.MasanphamNavigation)
                .ToListAsync();
        }

        // GET: api/HoaDons/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TbHoadon>> GetHoaDon(int id)
        {
            var hoaDon = await _context.TbHoadons
                .Include(h => h.MakhachhangNavigation)
                .Include(h => h.TbChitiethoadons)
                    .ThenInclude(ct => ct.MasanphamNavigation)
                .FirstOrDefaultAsync(h => h.Mahoadon == id);

            if (hoaDon == null)
            {
                return NotFound(new { message = "Không tìm thấy hóa đơn" });
            }

            return Ok(hoaDon);
        }

        // GET: api/HoaDons/KhachHang/5
        [HttpGet("KhachHang/{makhachhang}")]
        public async Task<ActionResult<IEnumerable<TbHoadon>>> GetHoaDonsByKhachHang(decimal makhachhang)
        {
            var hoaDons = await _context.TbHoadons
                .Where(h => h.Makhachhang == makhachhang)
                .Include(h => h.TbChitiethoadons)
                    .ThenInclude(ct => ct.MasanphamNavigation)
                .OrderByDescending(h => h.Ngay)
                .ToListAsync();

            return Ok(hoaDons);
        }

        // POST: api/HoaDons
        [HttpPost]
        public async Task<ActionResult<TbHoadon>> PostHoaDon([FromBody] HoaDonRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Tạo hóa đơn mới
            var hoaDon = new TbHoadon
            {
                Makhachhang = request.Makhachhang,
                Ngay = DateTime.Now,
                Tongtien = 0
            };

            _context.TbHoadons.Add(hoaDon);
            await _context.SaveChangesAsync();

            // Thêm chi tiết hóa đơn
            decimal tongTien = 0;
            foreach (var item in request.ChiTietHoaDons)
            {
                var sanPham = await _context.TbSanphams.FindAsync(item.Masanpham);
                if (sanPham == null)
                {
                    return BadRequest(new { message = $"Sản phẩm {item.Masanpham} không tồn tại" });
                }

                var chiTiet = new TbChitiethoadon
                {
                    Mahoadon = hoaDon.Mahoadon,
                    Masanpham = item.Masanpham,
                    Soluong = item.Soluong,
                    Dongia = sanPham.Dongia ?? 0
                };

                _context.TbChitiethoadons.Add(chiTiet);
                tongTien += chiTiet.Dongia * chiTiet.Soluong ?? 0;
            }

            // Cập nhật tổng tiền
            hoaDon.Tongtien = tongTien;
            await _context.SaveChangesAsync();

            // Lấy lại hóa đơn với đầy đủ thông tin
            var result = await _context.TbHoadons
                .Include(h => h.MakhachhangNavigation)
                .Include(h => h.TbChitiethoadons)
                    .ThenInclude(ct => ct.MasanphamNavigation)
                .FirstOrDefaultAsync(h => h.Mahoadon == hoaDon.Mahoadon);

            return CreatedAtAction(nameof(GetHoaDon), 
                new { id = hoaDon.Mahoadon }, result);
        }

        // DELETE: api/HoaDons/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteHoaDon(int id)
        {
            var hoaDon = await _context.TbHoadons
                .Include(h => h.TbChitiethoadons)
                .FirstOrDefaultAsync(h => h.Mahoadon == id);

            if (hoaDon == null)
            {
                return NotFound();
            }

            // Xóa chi tiết trước
            _context.TbChitiethoadons.RemoveRange(hoaDon.TbChitiethoadons);
            _context.TbHoadons.Remove(hoaDon);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }

    public class HoaDonRequest
    {
        public decimal Makhachhang { get; set; }
        public List<ChiTietHoaDonRequest> ChiTietHoaDons { get; set; } = new();
    }

    public class ChiTietHoaDonRequest
    {
        public int Masanpham { get; set; }
        public decimal Soluong { get; set; }
    }
}
