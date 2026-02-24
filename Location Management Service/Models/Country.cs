using System.ComponentModel.DataAnnotations;

namespace Location_Management_Service.Models
{
    public class Country
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(10)]
        public string Code { get; set; }  

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        public ICollection<State> States { get; set; }

        public DateTime? DeletedAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ModifiedAt { get; set; }
        public int? CreatedBy { get; set; }
        public int? DeletedBy { get; set; }
    }
}
