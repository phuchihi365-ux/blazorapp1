using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models
{
    [Table("KhachHang")]
    public class KhachHang
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaKH { get; set; } // Đã đổi Id thành MaKH cho khớp với SQL

        public string? TenKH { get; set; }
        public string? SDT { get; set; }
        public DateTime? NgayMua { get; set; }
    }
}