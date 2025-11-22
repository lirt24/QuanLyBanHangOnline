namespace QLBH_OnlineAPI.Models.DTOs
{
    public class LoginRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class RegisterRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Gender { get; set; }
        public string? Address { get; set; }
    }

    public class KhachHangLoginRequest
    {
        public string Taikhoan { get; set; } = string.Empty;
        public string Matkhau { get; set; } = string.Empty;
    }

    public class KhachHangRegisterRequest
    {
        public string Taikhoan { get; set; } = string.Empty;
        public string Matkhau { get; set; } = string.Empty;
        public string Hoten { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Gioitinh { get; set; }
        public string? Diachi { get; set; }
        public DateOnly? Ngaysinh { get; set; }
    }
}
