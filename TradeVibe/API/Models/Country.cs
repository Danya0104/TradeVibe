using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TradeVibe.API.Models
{
    [Table("Countries")]
    public class Country
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string CountryName { get; set; } = null!;

        [MaxLength(2)]
        public string? CountryCode { get; set; }   // e.g., "US", "PL"

        public bool? IsActive { get; set; } = true;

        [InverseProperty("Country")]
        public virtual ICollection<Address> Addresses { get; set; } = new List<Address>();
    }
}