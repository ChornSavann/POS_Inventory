using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POS_Inventory.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = "";
        [Required]
        public int Qty { get; set; }
        [Required]
        public int? ItemTypeId { get; set; }
        [Required]
        public int? UnitId { get; set; }
        [Required]
        public decimal Price { get; set; }
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Cost { get; set; }

        public string? Note { get; set; }

        [Display(Name = "Product Image")]
        [Required]
        public string? ImagePath { get; set; }


        public ICollection<Purchase>? Purchases { get; set; }
        public ICollection<OrderItem>? OrderItems { get; set; }

        public ICollection<Stock>? Sticks { get; set; }
        public IFormFile? ImageFile { get; set; } // <-- សម្រាប់ upload form

        // Navigation
        public  ItemType? ItemType { get; set; }
        public  Units? Unit { get; set; }
    }
}
