using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models
{
    [Table("ChiTietKhachHang")]
    public class ChiTietKhachHang
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        // Liên kết tài khoản
        public int TaiKhoanId { get; set; }

        [MaxLength(200)]
        public string HoTen { get; set; } = "";

        [MaxLength(255)]
        public string Email { get; set; } = "";

        // Thông tin giao hàng
        [Required]
        [MaxLength(20)]
        public string SoDienThoai { get; set; } = "";

        [Required]
        [MaxLength(500)]
        public string DiaChi { get; set; } = "";

        [MaxLength(200)]
        public string ThoiGianNhanHang { get; set; } = "";

        // Thông tin đơn hàng
        public long TamTinh { get; set; }

        [MaxLength(50)]
        public string? MaGiamGia { get; set; }

        public int PhanTramGiam { get; set; } = 0;

        public long TongSauGiam { get; set; }

        // Danh sách sản phẩm lưu dạng text
        [MaxLength(2000)]
        public string DanhSachSanPham { get; set; } = "";

        public DateTime NgayDat { get; set; } = DateTime.Now;

        [MaxLength(50)]
        public string TrangThai { get; set; } = "Chờ xác nhận";
    }
}