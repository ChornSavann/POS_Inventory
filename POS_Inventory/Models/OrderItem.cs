using POS_Inventory.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
public class OrderItem
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int OrderId { get; set; }

    [Required]
    public int ProductId { get; set; }

    // Quantity ordered
    [Required]
    public int Qty { get; set; }

    // Price at time of sale
    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

     //Total = Qty * Price
    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Total { get; set; }

    // Navigation
    public Order? Order { get; set; }
    public Product? Product { get; set; }
}
