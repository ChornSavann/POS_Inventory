using System.ComponentModel.DataAnnotations;

namespace POS_Inventory.Models
{
    public class Stock
    {
        public int Id { get; set; }

        [Required]
        public int ProductId { get; set; }   // FK to Product

        //[Required]
        //[Range(0, double.MaxValue)]
        public int Quantity { get; set; }    // Current stock quantity

        [StringLength(200)]
        public string ?Note { get; set; }     // Optional notes

        public DateTime LastUpdated { get; set; } = DateTime.Now;

        // Navigation property
        public  Product? Product { get; set; }
    }
}
