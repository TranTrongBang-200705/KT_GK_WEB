using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KT_GK_WEB.Models
{
    [Table("Users")]
    public class User
    {
        [Key]
        public int Id { get; set; }

        [StringLength(50)]
        [Required]
        public string Username { get; set; } = string.Empty;

        [StringLength(100)]
        [Required]
        public string Password { get; set; } = string.Empty;

        [StringLength(100)]
        public string? FullName { get; set; }

        [StringLength(50)]
        public string? Email { get; set; }

        [StringLength(20)]
        public string? Role { get; set; }
    }
}