using System.ComponentModel.DataAnnotations;
public class Order
{
    [Key]
    public int Id { get; set; }

    [Required]
    public DateTime OrderDate { get; set; } = DateTime.Now;

    [Required]
    public string InvoiceNo { get; set; } = "";

    [Required]
    public decimal SubTotal { get; set; }

    [Required]
    public decimal Discount { get; set; }

    [Required]
    public decimal GrandTotal { get; set; }

    public string? Note { get; set; }

    // Navigation
    public ICollection<OrderItem>? OrderItems { get; set; }
}
