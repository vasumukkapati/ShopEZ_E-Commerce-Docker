using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductService.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        public string? Name { get; set; }
        public string? Description { get; set; }

        [Range(typeof(decimal), "0", "79228162514264337593543950335", ErrorMessage = "Price cannot be negative")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        public string? ImageUrl { get; set; }
        public string? Category { get; set; }
        public bool FreeDelivery { get; set; }
        public string? Warranty { get; set; }
        public double Rating { get; set; }
        public string? Quality { get; set; }
        public bool ReturnAvailable { get; set; }
        public bool IsLatest { get; set; }
        public bool IsFastDeal { get; set; }
        public int Discount { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Stock cannot be negative")]
        public int Stock { get; set; }
    }
}
