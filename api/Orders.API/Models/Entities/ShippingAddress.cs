using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orders.API.Models.Entities
{
    [Table("shipping_addresses")]
    public class ShippingAddress
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("order_id")]
        public int OrderId { get; set; }

        [Required]
        [MaxLength(255)]
        [Column("street")]
        public string Street { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        [Column("city")]
        public string City { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        [Column("state")]
        public string State { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        [Column("zip_code")]
        public string ZipCode { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        [Column("country")]
        public string Country { get; set; } = string.Empty;

        // Navigation property
        public Order Order { get; set; } = null!;
    }
}
