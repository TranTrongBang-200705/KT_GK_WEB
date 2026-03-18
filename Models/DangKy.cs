using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KT_GK_WEB.Models
{
    [Table("DangKy")]
    public class DangKy
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "Mã đăng ký")]
        public int MaDK { get; set; }

        [Display(Name = "Ngày đăng ký")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? NgayDK { get; set; }

        [StringLength(10)]
        [Display(Name = "Mã sinh viên")]
        public string MaSV { get; set; } = string.Empty;

        // Navigation properties
        [ForeignKey("MaSV")]
        public virtual SinhVien? SinhVien { get; set; }
        public ICollection<ChiTietDangKy>? ChiTietDangKys { get; set; }
    }
}