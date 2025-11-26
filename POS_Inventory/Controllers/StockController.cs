using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POS_Inventory.Data;
using POS_Inventory.Models;
using System.Linq;

namespace POS_Inventory.Controllers
{
    public class StockController : Controller
    {
        private readonly AppDbContext _context;

        public StockController(AppDbContext context)
        {
            _context = context;
        }

        // List all stocks
        public async Task<IActionResult> Index()
        {
            var stocks = await _context.Stocks
                .Include(s => s.Product)
                .Select(s => new StockViewModel
                {
                    Id = s.Id,
                    Product = s.Product,
                    Note = s.Note,
                    LastUpdated = s.LastUpdated,
                    StockQuantity = s.Quantity,
                    PurchasedQuantity = _context.Purchases
                        .Where(p => p.ProductId == s.ProductId)
                        .Sum(p => p.Quantity)
                })
                .ToListAsync();

            return View(stocks);
        }

        // Create Stock - GET
        public IActionResult Create()
        {
            ViewBag.Products = _context.Products.Select(
                p => new { p.Id, p.Name }).ToList();
            return View();
        }

        // Create Stock - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
       
        public async Task<IActionResult> Create(Stock stock)
        {
            if (ModelState.IsValid)
            {
                // Check if stock for the product already exists
                var existingStock = await _context.Stocks
                    .FirstOrDefaultAsync(s => s.ProductId == stock.ProductId);

                if (existingStock != null)
                {
                    // Update quantity and LastUpdated
                    existingStock.Quantity += stock.Quantity;
                    existingStock.Note=stock.Note;
                    existingStock.LastUpdated = DateTime.Now;
                    _context.Stocks.Update(existingStock);
                }
                else
                {
                    // Add new stock record
                    stock.LastUpdated = DateTime.Now;
                    _context.Stocks.Add(stock);
                }

                await _context.SaveChangesAsync();
                TempData["success"] = "Stock saved successfully!";
                return RedirectToAction(nameof(Index));
            }

            // If model state is invalid, reload products for dropdown
            ViewBag.Products = _context.Products
                .Select(p => new { p.Id, p.Name })
                .ToList();

            return View(stock);
        }
        // GET: Stock/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var stock = await _context.Stocks
                .Include(s => s.Product) // Optional, if you want product info
                .FirstOrDefaultAsync(s => s.Id == id);

            if (stock == null)
                return NotFound();

            ViewBag.Products = _context.Products
                .Select(p => new { p.Id, p.Name })
                .ToList();

            return View(stock);
        }

        // POST: Stock/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Stock stock)
        {
            if (id != stock.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    stock.LastUpdated = DateTime.Now; // Update timestamp
                    _context.Stocks.Update(stock);
                    await _context.SaveChangesAsync();
                    TempData["success"] = "Stock updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!StockExists(stock.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Products = _context.Products
                .Select(p => new { p.Id, p.Name })
                .ToList();
            return View(stock);
        }

        private bool StockExists(int id)
        {
            return _context.Stocks.Any(e => e.Id == id);
        }

        public async Task<IActionResult>Delete(int id)
        {
            var stock =await _context.Stocks.FindAsync(id);
            if (stock == null) return NotFound();
            _context.Stocks.Remove(stock);
            await _context.SaveChangesAsync();
            TempData["success"] = "Stock Delete successfully!";
            return RedirectToAction(nameof(Index));
        }

    }
}
