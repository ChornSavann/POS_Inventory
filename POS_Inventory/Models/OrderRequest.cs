using System.Collections.Generic;

public class OrderRequest
{
    public string CustomerName { get; set; } = "";
    public string CustomerPhone { get; set; } = "";
    public string CustomerAddress { get; set; } = "";
    public List<OrderItemDto> ?Items { get; set; }
}

public class OrderItemDto
{
    public int Id { get; set; }
    public int Qty { get; set; }
    public decimal Price { get; set; }
}
