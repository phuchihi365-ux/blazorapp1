using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp1.Models
{
    [Table("ChiTietHoaDon")]
    [PrimaryKey(nameof(MaHD), nameof(MaSP))] // Báo cho C# biết dùng 2 cột này làm Khóa
    public class ChiTietHoaDon
    {
        // ĐÃ XÓA CỘT Id
        public string MaHD { get; set; } = null!;
        public string MaSP { get; set; } = null!;
        public int SoLuong { get; set; }
        public long DonGia { get; set; }
        public long ThanhTien { get; set; }
        public string? NhanVien { get; set; }
    }
}