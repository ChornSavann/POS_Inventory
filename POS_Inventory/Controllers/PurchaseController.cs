using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POS_Inventory.Data;
using POS_Inventory.Models;

namespace POS_Inventory.Controllers
{
    public class PurchaseController : Controller
    {
        private readonly AppDbContext _context;

        public PurchaseController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Purchase
        public async Task<IActionResult> Index()
        {
            var purchases = await _context.Purchases
                .Include(p => p.Supplier)
                .Include(p => p.Product)
                .OrderByDescending(p => p.PurchaseDate) // optional: newest first
                .ToListAsync();

            return View(purchases);
        }


        // GET: Purchase/Create
        public IActionResult Create()
        {
            ViewBag.Products = _context.Products.ToList();
            ViewBag.Suppliers = _context.Suppliers.ToList();
            return View();
        }

        // POST: Purchase/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Purchase purchase)
        {
            if (ModelState.IsValid)
            {
                // Add the purchase
                _context.Purchases.Add(purchase);

                // Update Product quantity
                var product = await _context.Products
                    .FirstOrDefaultAsync(p => p.Id == purchase.ProductId);

                // Update stock
                var stock = await _context.Stocks
                    .FirstOrDefaultAsync(s => s.ProductId == purchase.ProductId);

                if (product != null)
                {
                    product.Qty += purchase.Quantity;

                    if (stock != null)
                    {
                        stock.Quantity += purchase.Quantity;
                        stock.LastUpdated = DateTime.Now;
                    }
                    else
                    {
                        _context.Stocks.Add(new Stock
                        {
                            ProductId = purchase.ProductId,
                            Quantity = purchase.Quantity,
                            LastUpdated = DateTime.Now
                        });
                    }
                }

                await _context.SaveChangesAsync();

                TempData["success"] = "Purchase created successfully!";
                return RedirectToAction(nameof(Index));
            }

            // Reload dropdowns
            ViewBag.Products = _context.Products.ToList();
            ViewBag.Suppliers = _context.Suppliers.ToList();

            return View(purchase);
        }


        // GET: Purchase/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var purchase = await _context.Purchases
                .Include(p => p.Product)
                .Include(p => p.Supplier)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (purchase == null)
                return NotFound();

            // Load dropdown data
            ViewBag.Products = _context.Products.ToList();
            ViewBag.Suppliers = _context.Suppliers.ToList();

            return View(purchase);
        }

        // POST: Purchase/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Purchase purchase)
        {
            if (id != purchase.Id)
                return NotFound();

            if (!ModelState.IsValid)
            {
                ViewBag.Products = _context.Products.ToList();
                ViewBag.Suppliers = _context.Suppliers.ToList();
                return View(purchase);
            }

            var oldPurchase = await _context.Purchases.AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);
            if (oldPurchase == null)
                return NotFound();

            // Update purchase
            _context.Purchases.Update(purchase);

            // Update stock
            var stock = await _context.Stocks.FirstOrDefaultAsync(s => s.ProductId == purchase.ProductId);
            if (stock != null)
            {
                int qtyDiff = purchase.Quantity - oldPurchase.Quantity;
                stock.Quantity += qtyDiff;
                stock.LastUpdated = DateTime.Now;
                _context.Stocks.Update(stock);
            }

            // Optional: update Product.Qty if you track it separately
            var product = await _context.Products.FindAsync(purchase.ProductId);
            if (product != null)
            {
                int qtyDiff = purchase.Quantity - oldPurchase.Quantity;
                product.Qty += qtyDiff;
                _context.Products.Update(product);
            }

            await _context.SaveChangesAsync();

            TempData["success"] = "Purchase updated and stock adjusted!";
            return RedirectToAction(nameof(Index));
        }




        //[HttpPost, ActionName("Delete")]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Delete(int id)
        //{
        //    // Find the Purchase to delete
        //    var purchase = await _context.Purchases.FindAsync(id);
        //    if (purchase == null)
        //        return NotFound();

        //    // Update Stock
        //    var stock = await _context.Stocks.FirstOrDefaultAsync(s => s.ProductId == purchase.ProductId);
        //    if (stock != null)
        //    {
        //        stock.Quantity -= purchase.Quantity; // Reduce stock
        //        if (stock.Quantity < 0) stock.Quantity = 0; // Safety check
        //        stock.LastUpdated = DateTime.Now;
        //        _context.Stocks.Update(stock);
        //    }

        //    // Update Product Qty (total purchased quantity)
        //    var product = await _context.Products.FindAsync(purchase.ProductId);
        //    if (product != null)
        //    {
        //        // Recalculate total purchased quantity for this product
        //        product.Qty = await _context.Purchases
        //            .Where(p => p.ProductId == product.Id && p.Id != id)
        //            .SumAsync(p => p.Quantity);

        //        _context.Products.Update(product);
        //    }

        //    // Delete the Purchase
        //    _context.Purchases.Remove(purchase);
        //    await _context.SaveChangesAsync();

        //    TempData["success"] = "Purchase deleted and stock/product quantities updated!";
        //    return RedirectToAction(nameof(Index));
        //}
        //[HttpGet]
       
        public async Task<IActionResult> Delete(int id)
        {
            var purchase = await _context.Purchases.FindAsync(id);
            if (purchase == null)
                return NotFound();

            var QtyInProduct = await _context.Products.FindAsync(purchase.ProductId);

            if (QtyInProduct == null)
            {
                TempData["error"] = "Product not found!";
                return RedirectToAction(nameof(Index));
            }

            // Check stock usage
            if (QtyInProduct.Qty < purchase.Quantity)
            {
                TempData["error"] = "Cannot delete! Stock already used.";
                return RedirectToAction(nameof(Index));
            }

            // Deduct qty
            QtyInProduct.Qty -= purchase.Quantity;

            // Update product qty
            _context.Products.Update(QtyInProduct);

            // Remove purchase record
            _context.Purchases.Remove(purchase);

            await _context.SaveChangesAsync();

            TempData["success"] = "Purchase deleted successfully!";
            return RedirectToAction(nameof(Index));
        }


    }
}
