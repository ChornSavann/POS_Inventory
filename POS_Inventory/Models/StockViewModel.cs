namespace POS_Inventory.Models
{
    public class StockViewModel
    {
        public int Id { get; set; }
        public Product? Product { get; set; }
        public string? Note { get; set; }
        public DateTime LastUpdated { get; set; }

        public int StockQuantity { get; set; }      // Current stock
        public int PurchasedQuantity { get; set; }  // Total purchased qty
    }
}
