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

        public async Task<(bool ThanhCong, string ThongBao)> LuuDonHangAsync(
            TaiKhoan taiKhoan, string soDienThoai, string diaChi,
            string thoiGianNhanHang, List<GioHangItem> items,
            string? maGiamGia, int phanTramGiam, long tongSauGiam)
        {
            using var db = _contextFactory.CreateDbContext();
            using var transaction = await db.Database.BeginTransactionAsync();

            try
            {
                var sdtClean = soDienThoai.Trim();

                // 1. TÌM HOẶC TẠO KHÁCH HÀNG
                var khachHang = await db.KhachHangs.FirstOrDefaultAsync(k => k.SDT == sdtClean);

                if (khachHang == null)
                {
                    khachHang = new KhachHang
                    {
                        TenKH = taiKhoan.HoTen,
                        SDT = sdtClean,
                        NgayMua = DateTime.Now
                    };
                    db.KhachHangs.Add(khachHang);
                    await db.SaveChangesAsync();
                }

                // 2. TẠO HÓA ĐƠN
                string maHD = "WEB" + DateTime.Now.ToString("ddMMyyHHmmss");
                var hoaDon = new HoaDon
                {
                    MaHD = maHD,
                    NgayBan = DateTime.Now,
                    TongTien = tongSauGiam,
                    NhanVien = "Hệ thống Web",
                    MaKH = khachHang.MaKH, // SỬA CHỖ NÀY: Dùng khachHang.MaKH thay vì khachHang.Id
                    NguonDon = "Web Online",
                    TrangThai = "Chờ xác nhận"
                };
                db.HoaDons.Add(hoaDon);
                await db.SaveChangesAsync();

                // 3. LƯU CHI TIẾT HÓA ĐƠN
                foreach (var item in items)
                {
                    db.ChiTietHoaDons.Add(new ChiTietHoaDon
                    {
                        MaHD = maHD,
                        MaSP = item.SanPham.MãSảnPhẩm!,
                        SoLuong = item.SoLuong,
                        DonGia = item.SanPham.GiáThànhVnđ ?? 0,
                        ThanhTien = item.ThanhTien,
                        NhanVien = "Hệ thống Web"
                    });
                }

                await db.SaveChangesAsync();
                await transaction.CommitAsync();

                return (true, $"Mã đơn hàng: {maHD}");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return (false, "Lỗi hệ thống khi lưu đơn: " + ex.Message);
            }
        }
    }
}