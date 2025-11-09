using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trampfit.Data.Entities
{
    public class UserMaster
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }
        [Required]
        public short RoleID { get; set; }
        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; } = "";
        [MaxLength(100)]
        public string? LastName { get; set; }
        [Required]
        [MaxLength(100)]
        public string Email { get; set; } = "";
        [Required]
        [MaxLength(100)]
        public string Password { get; set; } = "";
        [Required]
        [MaxLength(255)]
        public string PasswordHash { get; set; } = "";
        [Required]
        [MaxLength(10)]
        public string MobileNo { get; set; } = "";
        [Required]
        [MaxLength(255)]
        public string ProfilePhoto { get; set; } = "";
        [Required]
        public DateTime CreatedDate { get; set; }
        [Required]
        public DateTime ModifiedDate { get; set; }
        [Required]
        public bool IsActive { get; set; }
    }
}
