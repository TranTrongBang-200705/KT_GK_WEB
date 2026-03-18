using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KT_GK_WEB.Models
{
    [Table("NganhHoc")]
    public class NganhHoc
    {
        [Key]
        [StringLength(4)]
        [Display(Name = "Mã ngành")]
        public string MaNganh { get; set; } = string.Empty;

        [StringLength(30)]
        [Display(Name = "Tên ngành")]
        public string TenNganh { get; set; } = string.Empty;

        // Navigation properties
        public ICollection<SinhVien>? SinhViens { get; set; }
    }
}