using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MarketPlace.Domain.Entities
{
    public class BrandBlock
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int BrandId { get; set; }

        [Required]
        [MaxLength(500)]
        public string Reason { get; set; }

        public string AdminId { get; set; }

        public DateTime BlockedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UnblockedAt { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation Properties
        [ForeignKey("BrandId")]
        public virtual Brand Brand { get; set; }
    }
}
