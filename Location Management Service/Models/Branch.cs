using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Location_Management_Service.Models
{
    public class Branch
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(20)]
        public string Code { get; set; }

        [Required]
        [MaxLength(150)]
        public string Name { get; set; }

        [Required]
        [ForeignKey("City")]

        public int CityId { get; set; }
        public City City { get; set; }

        
        //[Required]
        //[ForeignKey("Area")]
        //public int AreaId { get; set; }
        //public Area Area { get; set; }

        [Required]
        [MaxLength(300)]
        public string Address { get; set; }

        [MaxLength(15)]
        public string Contact { get; set; }

        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; }

        [MaxLength(150)]
        public string BranchManager { get; set; }

        public DateTime? DeletedAt { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ModifiedAt { get; set; }
        public int? CreatedBy { get; set; }
        public int? DeletedBy { get; set; }
    }
}
