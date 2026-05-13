using Microsoft.EntityFrameworkCore;
using BlazorApp1.Models;

namespace BlazorApp1.Services
{
    public class SanPhamService
    {
        private readonly Ltcsdl2Context _context;

        public SanPhamService(Ltcsdl2Context context)
        {
            _context = context;
        }

        // 1. Hàm lấy danh sách tất cả sản phẩm (Bạn đã có)
        public async Task<List<SanPham>> GetDanhSachSanPhamAsync()
        {
            return await _context.SanPhams.ToListAsync();
        }

        public async Task<SanPham?> GetSanPhamTheoMaAsync(string maSp)
        {
            // Thay dòng FindAsync cũ bằng dòng này:
            return await _context.SanPhams.FirstOrDefaultAsync(sp => sp.MãSảnPhẩm == maSp);
        }

        // 3. Hàm Thêm mới
        public async Task ThemSanPhamAsync(SanPham sp)
        {
            _context.SanPhams.Add(sp);
            await _context.SaveChangesAsync();
        }

        // 4. Hàm Cập nhật (Sửa)
        public async Task CapNhatSanPhamAsync(SanPham sp)
        {
            _context.SanPhams.Update(sp);
            await _context.SaveChangesAsync();
        }

        // 5. Hàm Xóa
        public async Task XoaSanPhamAsync(string maSp)
        {
            var sp = await _context.SanPhams.FindAsync(maSp);
            if (sp != null)
            {
                _context.SanPhams.Remove(sp);
                await _context.SaveChangesAsync();
            }
        }
    }
}