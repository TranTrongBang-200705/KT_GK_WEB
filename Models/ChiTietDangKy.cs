using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KT_GK_WEB.Models
{
    [Table("ChiTietDangKy")]
    public class ChiTietDangKy
    {
        [Key]
        [Column(Order = 0)]
        [Display(Name = "Mã đăng ký")]
        public int MaDK { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(6)]
        [Display(Name = "Mã học phần")]
        public string MaHP { get; set; } = string.Empty;

        // Navigation properties
        [ForeignKey("MaDK")]
        public virtual DangKy? DangKy { get; set; }

        [ForeignKey("MaHP")]
        public virtual HocPhan? HocPhan { get; set; }
    }
}