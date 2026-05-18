using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models
{
    [Table("HoaDon")]
    public class HoaDon
    {
        [Key]
        public string MaHD { get; set; } = null!;
        // test push
        public DateTime? NgayBan { get; set; }

        public long? TongTien { get; set; }

        public string? NhanVien { get; set; }

        public int? MaKH { get; set; }

        // Bổ sung 2 dòng này để hết báo lỗi đỏ:
        public string? NguonDon { get; set; }

        public string? TrangThai { get; set; }
    }
}