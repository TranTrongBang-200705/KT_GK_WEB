using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KT_GK_WEB.Models
{
    [Table("HocPhan")]
    public class HocPhan
    {
        [Key]
        [StringLength(6)]
        [Display(Name = "Mã học phần")]
        public string MaHP { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tên học phần không được để trống")]
        [StringLength(30)]
        [Display(Name = "Tên học phần")]
        public string TenHP { get; set; } = string.Empty;

        [Display(Name = "Số tín chỉ")]
        public int? SoTinChi { get; set; }

        // Số lượng dự kiến sinh viên (sẽ giảm dần khi đăng ký)
        [Display(Name = "Số lượng dự kiến")]
        public int SoLuongDuKien { get; set; } = 50;

        // Navigation properties
        public ICollection<ChiTietDangKy>? ChiTietDangKys { get; set; }
    }
}