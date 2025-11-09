using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trampfit.Data.Entities
{
    public class MasterAmenities
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public short ID { get; set; }
        [Required]
        [MaxLength(200)]
        public string AmenityName { get; set; } = "";
        [Required]
        [MaxLength(200)]
        public string Description { get; set; } = "";
        [Required]
        [MaxLength(255)]
        public string AmenityPhotoIcon { get; set; } = "";
        [Required]
        public bool IsActive { get; set; }
    }
}
