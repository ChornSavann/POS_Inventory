using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POS_Inventory.Data;
using POS_Inventory.Models;

public class OrderController : Controller
{
    private readonly AppDbContext _context;

    public OrderController(AppDbContext context)
    {
        _context = context;
    }

    // ============================
    // GET: Order/Create
    // ============================
    public IActionResult Create()
    {
        ViewBag.Products = _context.Products.ToList();

        // Auto-generate invoice number
        string invoice = "INV-" + DateTime.Now.ToString("yyyyMMddHHmmss");
        ViewBag.InvoiceNo = invoice;

        return View();
    }

    // ============================
    // POST: Order/Create
    // ============================
    [HttpPost]
    public IActionResult Create(Order order, List<OrderItem> OrderItems)
    {
        if (OrderItems == null || OrderItems.Count == 0)
        {
            ModelState.AddModelError("", "Cart is empty!");
            ViewBag.Products = _context.Products.ToList();
            return View(order);
        }

        // Calculate totals from server side for security
        decimal subtotal = OrderItems.Sum(i => i.Qty * i.Price);
        order.SubTotal = subtotal;
        order.GrandTotal = subtotal - order.Discount;

        // Save Order
        _context.Orders.Add(order);
        _context.SaveChanges();

        // Save Order Items
        foreach (var item in OrderItems)
        {
            item.OrderId = order.Id; // FK
            item.Total = item.Qty * item.Price;

            _context.OrderItems.Add(item);

            // Decrease stock (if needed)
            var product = _context.Products.Find(item.ProductId);
            product.Qty -= item.Qty;
        }

        _context.SaveChanges();

        TempData["success"] = "Order saved successfully!";
        return RedirectToAction("Index");
    }

    // ============================
    // GET: Order/Index (Order List)
    // ============================
    public IActionResult Index()
    {
         var Products = _context.Products.ToList();
        return View(Products);
    }

    // ============================
    // GET: Order/Details/{id}
    // ============================



    //[HttpPost]
    //public IActionResult CheckoutAjax(string cartJson, decimal discount)
    //{
    //    var OrderItem = System.Text.Json.JsonSerializer.Deserialize<List<OrderItem>>(cartJson);

    //    Order order = new Order();
    //    order.InvoiceNo = "INV-" + DateTime.Now.ToString("yyyyMMddHHmmss");
    //    order.OrderDate = DateTime.Now;
    //    order.Discount = discount;
    //    order.SubTotal = OrderItem.Sum(i => i.Qty * i.Price);
    //    order.GrandTotal = order.SubTotal - discount;

    //    _context.Orders.Add(order);
    //    _context.SaveChanges();

    //    foreach (var item in OrderItem)
    //    {
    //        _context.OrderItems.Add(new OrderItem
    //        {
    //            OrderId = order.Id,
    //            ProductId = item.Id,
    //            Qty = item.Qty,
    //            Price = item.Price,
    //            Total = item.Qty * item.Price
    //        });
    //    }

    //    _context.SaveChanges();

    //    return Json(new { success = true });
    //}

}
