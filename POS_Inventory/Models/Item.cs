
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace POS_Inventory.Models
{
    public class Item
    {
        [Key]
        public int Id { get; set; }

        // Foreign key for ItemType
        public int ItemTypeId { get; set; }
        public ItemType? Type { get; set; }

        // Foreign key for Unit
        public int UnitId { get; set; }
        public Units? Unit { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }   // Selling price
        [Column(TypeName = "decimal(18,2)")]
        public decimal Cost { get; set; }    // Cost price
        public string? Note { get; set; }    // Optional note
    }

}
