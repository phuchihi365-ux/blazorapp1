using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models
{
    [Table("TaiKhoan")]
    public class TaiKhoan
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Ho { get; set; } = "";

        [Required]
        [MaxLength(100)]
        public string Ten { get; set; } = "";

        [Required]
        [MaxLength(255)]
        public string Email { get; set; } = "";

        [Required]
        [MaxLength(255)]
        public string MatKhauHash { get; set; } = "";

        public DateTime NgayTao { get; set; } = DateTime.Now;

        [NotMapped]
        public string HoTen => $"{Ho} {Ten}".Trim();
    }
}