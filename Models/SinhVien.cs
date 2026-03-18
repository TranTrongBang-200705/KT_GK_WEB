using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KT_GK_WEB.Models
{
    [Table("SinhVien")]
    public class SinhVien
    {
        [Key]
        [StringLength(10)]
        [Display(Name = "Mã sinh viên")]
        public string MaSV { get; set; } = string.Empty;

        [Required(ErrorMessage = "Họ tên không được để trống")]
        [StringLength(50)]
        [Display(Name = "Họ tên")]
        public string HoTen { get; set; } = string.Empty;

        [StringLength(5)]
        [Display(Name = "Giới tính")]
        public string? GioiTinh { get; set; }

        [Display(Name = "Ngày sinh")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? NgaySinh { get; set; }

        [StringLength(50)]
        [Display(Name = "Hình ảnh")]
        public string? Hinh { get; set; }

        [StringLength(4)]
        [Display(Name = "Mã ngành")]
        public string MaNganh { get; set; } = string.Empty;

        // Navigation properties
        [ForeignKey("MaNganh")]
        public virtual NganhHoc? NganhHoc { get; set; }
        public ICollection<DangKy>? DangKys { get; set; }
    }
}