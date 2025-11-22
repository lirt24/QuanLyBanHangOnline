using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLBH_OnlineAPI.Models;

namespace QLBH_OnlineAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DanhMucsController : ControllerBase
    {
        private readonly DbQuanlybanhangContext _context;

        public DanhMucsController(DbQuanlybanhangContext context)
        {
            _context = context;
        }

        // --- (R)EAD: Lấy tất cả danh mục ---
        // GET: api/DanhMucs
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TbDanhmuc>>> GetDanhMucs()
        {
            return await _context.TbDanhmucs.ToListAsync();
        }

        // --- (R)EAD: Lấy 1 danh mục theo ID ---
        // GET: api/DanhMucs/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TbDanhmuc>> GetDanhMuc(int id)
        {
            var danhMuc = await _context.TbDanhmucs.FindAsync(id);

            if (danhMuc == null)
            {
                return NotFound();
            }

            return Ok(danhMuc);
        }

        // --- (C)REATE: Tạo mới 1 danh mục ---
        // POST: api/DanhMucs
        // [Authorize(Roles = "Admin")] // Tạm thời bỏ để test
        [HttpPost]
        public async Task<ActionResult<TbDanhmuc>> PostDanhMuc([FromBody] TbDanhmuc tbDanhmuc)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _context.TbDanhmucs.Add(tbDanhmuc);
            await _context.SaveChangesAsync();

            // Trả về một mã 201 Created, kèm theo danh mục vừa tạo
            return CreatedAtAction(nameof(GetDanhMuc), new { id = tbDanhmuc.Madanhmuc }, tbDanhmuc);
        }

        // --- (U)PDATE: Cập nhật 1 danh mục ---
        // PUT: api/DanhMucs/5
        // [Authorize(Roles = "Admin")] // Tạm thời bỏ để test
        [HttpPut("{id}")]
        public async Task<IActionResult> PutDanhMuc(int id, [FromBody] TbDanhmuc tbDanhmuc)
        {
            if (id != tbDanhmuc.Madanhmuc)
            {
                return BadRequest("ID không khớp");
            }

            // Đánh dấu đối tượng này là "đã bị sửa đổi"
            _context.Entry(tbDanhmuc).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // Kiểm tra xem ID có thực sự tồn tại không
                if (!_context.TbDanhmucs.Any(e => e.Madanhmuc == id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent(); // Trả về mã 204 No Content (thành công)
        }

        // --- (D)ELETE: Xóa 1 danh mục ---
        // DELETE: api/DanhMucs/5
        // [Authorize(Roles = "Admin")] // Tạm thời bỏ để test
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDanhMuc(int id)
        {
            var danhMuc = await _context.TbDanhmucs.FindAsync(id);
            if (danhMuc == null)
            {
                return NotFound();
            }

            _context.TbDanhmucs.Remove(danhMuc);
            await _context.SaveChangesAsync();

            return NoContent(); // Trả về mã 204 No Content (thành công)
        }
    }
}
