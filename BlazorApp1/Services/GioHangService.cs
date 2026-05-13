using BlazorApp1.Models;

namespace BlazorApp1.Services
{
    // Model đại diện cho 1 dòng trong giỏ hàng
    public class GioHangItem
    {
        public SanPham SanPham { get; set; } = null!;
        public int SoLuong { get; set; }
        public long ThanhTien => (SanPham.GiáThànhVnđ ?? 0) * SoLuong;
    }

    // Service quản lý giỏ hàng (Singleton — dùng chung toàn app)
    public class GioHangService
    {
        private readonly List<GioHangItem> _items = new();

        // Sự kiện để các component tự cập nhật khi giỏ thay đổi
        public event Action? OnChange;

        public IReadOnlyList<GioHangItem> Items => _items.AsReadOnly();

        public int TongSoLuong => _items.Sum(i => i.SoLuong);

        public long TongTien => _items.Sum(i => i.ThanhTien);

        // Thêm sản phẩm vào giỏ (nếu đã có thì cộng số lượng)
        public void ThemVaoGio(SanPham sp, int soLuong = 1)
        {
            var item = _items.FirstOrDefault(i => i.SanPham.MãSảnPhẩm == sp.MãSảnPhẩm);
            if (item != null)
            {
                // Không vượt quá tồn kho
                int maxCo = (int)(sp.TồnKho ?? 0);
                item.SoLuong = Math.Min(item.SoLuong + soLuong, maxCo);
            }
            else
            {
                _items.Add(new GioHangItem { SanPham = sp, SoLuong = soLuong });
            }
            OnChange?.Invoke();
        }

        // Cập nhật số lượng của 1 sản phẩm
        public void CapNhatSoLuong(string? maSP, int soLuong)
        {
            var item = _items.FirstOrDefault(i => i.SanPham.MãSảnPhẩm == maSP);
            if (item == null) return;

            if (soLuong <= 0)
                _items.Remove(item);
            else
                item.SoLuong = soLuong;

            OnChange?.Invoke();
        }

        // Xoá 1 sản phẩm khỏi giỏ
        public void XoaKhoiGio(string? maSP)
        {
            var item = _items.FirstOrDefault(i => i.SanPham.MãSảnPhẩm == maSP);
            if (item != null)
            {
                _items.Remove(item);
                OnChange?.Invoke();
            }
        }

        // Xoá toàn bộ giỏ hàng
        public void XoaGio()
        {
            _items.Clear();
            OnChange?.Invoke();
        }
    }
}