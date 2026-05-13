using BlazorApp1.Models;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp1.Services
{
    public class DonHangService
    {
        private readonly IDbContextFactory<Ltcsdl2Context> _contextFactory;

        public DonHangService(IDbContextFactory<Ltcsdl2Context> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<bool> LuuDonHangAsync(
            TaiKhoan taiKhoan,
            string soDienThoai,
            string diaChi,
            string thoiGianNhanHang,
            List<GioHangItem> items,
            string? maGiamGia,
            int phanTramGiam,
            long tongSauGiam)
        {
            try
            {
                // Tạo chuỗi tóm tắt sản phẩm
                var danhSachSP = string.Join(" | ", items.Select(i =>
                    $"{i.SanPham.TênSảnPhẩm} x{i.SoLuong} = {i.ThanhTien:N0}đ"));

                using var db = _contextFactory.CreateDbContext();
                db.ChiTietKhachHangs.Add(new ChiTietKhachHang
                {
                    TaiKhoanId = taiKhoan.Id,
                    HoTen = taiKhoan.HoTen,
                    Email = taiKhoan.Email,
                    SoDienThoai = soDienThoai.Trim(),
                    DiaChi = diaChi.Trim(),
                    ThoiGianNhanHang = thoiGianNhanHang.Trim(),
                    TamTinh = items.Sum(i => i.ThanhTien),
                    MaGiamGia = string.IsNullOrEmpty(maGiamGia) ? null : maGiamGia,
                    PhanTramGiam = phanTramGiam,
                    TongSauGiam = tongSauGiam,
                    DanhSachSanPham = danhSachSP,
                    NgayDat = DateTime.Now,
                    TrangThai = "Chờ xác nhận"
                });

                await db.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}