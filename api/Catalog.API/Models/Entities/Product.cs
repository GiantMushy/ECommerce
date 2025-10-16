using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Catalog.API.Models.Entities
{
    [Table("products")]
    public class Product
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        [Column("name")]
        public string Name { get; set; } = string.Empty;

        [MaxLength(1000)]
        [Column("description")]
        public string Description { get; set; } = string.Empty;

        [Column("price")]
        [Required]
        public decimal Price { get; set; }

        [Column("category_id")]
        public int CategoryId { get; set; }

        // Navigation property
        public Category Category { get; set; } = null!;
    }
}
