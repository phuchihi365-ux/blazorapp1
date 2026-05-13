using BlazorApp1.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace BlazorApp1.Services
{
    public class AuthService
    {
        private readonly IDbContextFactory<Ltcsdl2Context> _contextFactory;
        private TaiKhoan? _nguoiDungHienTai;

        public event Action? OnChange;

        public TaiKhoan? NguoiDungHienTai => _nguoiDungHienTai;
        public bool DaDangNhap => _nguoiDungHienTai != null;

        public AuthService(IDbContextFactory<Ltcsdl2Context> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        // Đăng ký tài khoản — lưu vào database
        public async Task<(bool ThanhCong, string ThongBao)> DangKyAsync(
            string ho, string ten, string email, string matKhau)
        {
            if (string.IsNullOrWhiteSpace(ho) || string.IsNullOrWhiteSpace(ten))
                return (false, "Vui lòng nhập họ và tên.");

            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
                return (false, "Email không hợp lệ.");

            if (matKhau.Length < 6)
                return (false, "Mật khẩu phải có ít nhất 6 ký tự.");

            using var db = _contextFactory.CreateDbContext();

            bool emailTonTai = await db.TaiKhoans
                .AnyAsync(tk => tk.Email.ToLower() == email.Trim().ToLower());

            if (emailTonTai)
                return (false, "Email này đã được đăng ký.");

            db.TaiKhoans.Add(new TaiKhoan
            {
                Ho = ho.Trim(),
                Ten = ten.Trim(),
                Email = email.Trim().ToLower(),
                MatKhauHash = HashMatKhau(matKhau),
                NgayTao = DateTime.Now
            });

            await db.SaveChangesAsync();
            return (true, "Đăng ký thành công! Vui lòng đăng nhập.");
        }

        // Đăng nhập — kiểm tra từ database
        public async Task<(bool ThanhCong, string ThongBao)> DangNhapAsync(
            string email, string matKhau)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(matKhau))
                return (false, "Vui lòng nhập đầy đủ thông tin.");

            using var db = _contextFactory.CreateDbContext();

            var tk = await db.TaiKhoans.FirstOrDefaultAsync(t =>
                t.Email == email.Trim().ToLower() &&
                t.MatKhauHash == HashMatKhau(matKhau));

            if (tk == null)
                return (false, "Email hoặc mật khẩu không đúng.");

            _nguoiDungHienTai = tk;
            OnChange?.Invoke();
            return (true, $"Chào mừng {tk.HoTen}!");
        }

        // Đăng xuất
        public void DangXuat()
        {
            _nguoiDungHienTai = null;
            OnChange?.Invoke();
        }

        // Hash mật khẩu bằng SHA256
        private static string HashMatKhau(string matKhau)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(matKhau));
            return Convert.ToHexString(bytes).ToLower();
        }
    }
}