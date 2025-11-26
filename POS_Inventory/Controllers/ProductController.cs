

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POS_Inventory.Data;
using POS_Inventory.Models;
using X.PagedList;


namespace POS_Inventory.Controllers
{
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ProductController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        //public IActionResult Index(int? page)
        //{
        //    int pageSize = 4; // items per page
        //    int pageNumber = page ?? 1;

        //    var products = _context.Products
        //        .Include(p => p.ItemType)
        //        .Include(p => p.Unit)
        //        .Include(p => p.Purchases) // load purchases
        //        .OrderByDescending(p => p.Id);

        //    return View(products.ToPagedList(pageNumber, pageSize));
        //}



        // GET: Product
        public IActionResult Index(string search, int page = 1)
        {
            int pageSize = 3;

            var query = _context.Products
                .Include(p => p.ItemType)
                .Include(p => p.Unit)
                .Include(p => p.Purchases)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                search = search.Trim(); // important
                query = query.Where(p => p.Name.Contains(search));
            }

            var products = query
                .OrderBy(p => p.Name)
                .ToPagedList(page, pageSize);

            ViewBag.Search = search;

            return View(products);
        }


        //public IActionResult Index()
        //{
        //    var products = _context.Products
        //        .Include(p => p.ItemType)
        //        .Include(p => p.Unit)
        //        .ToList();

        //    return View(products);
        //}


        // GET: Create
        public IActionResult Create()
        {
            ViewBag.ItemTypes = _context.ItemTypes.Select(x => new { x.Id, x.ItemtypeName }).ToList();
            ViewBag.Units = _context.Units.Select(x => new { x.Id, x.Name }).ToList();
    
            //ViewBag.ItemTypes = _context.ItemTypes.ToList();
            //ViewBag.Units = _context.Unit.ToList();
            return View();
        }

        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product)
        {
           
            if (ModelState.IsValid)
            {
                // Return the same view to show validation messages
                return View(product);
            }

            if (!ModelState.IsValid)
            {
                // Upload Image
                if (product.ImageFile != null)
                {
                    string uploadDir = Path.Combine(_env.WebRootPath, "Image/product");
                    if (!Directory.Exists(uploadDir))
                        Directory.CreateDirectory(uploadDir);

                    string uniqueName = Guid.NewGuid().ToString() + Path.GetExtension(product.ImageFile.FileName);
                    string filePath = Path.Combine(uploadDir, uniqueName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await product.ImageFile.CopyToAsync(stream);
                    }

                    product.ImagePath = "/Image/product/" + uniqueName;
                }

                await _context.AddAsync(product);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Product created successfully!";
                return RedirectToAction(nameof(Index));
            }

            return View(product);
        }

        [HttpGet]
        
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _context.Products
                .Include(p => p.ItemType)
                .Include(p => p.Unit)
                .Include(p=>p.Purchases)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
                return NotFound();

            // Do NOT calculate Qty from purchases
            // product.Qty stays as it is in the database

            ViewBag.ItemTypes = _context.ItemTypes.ToList();
            ViewBag.Units = _context.Units.ToList();
            return View(product);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Edit(int id, Product product)
        {
            var existingProduct = await _context.Products
                .Include(p => p.Purchases)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (existingProduct == null)
                return NotFound();

            if (!ModelState.IsValid)
            {
                // Handle image upload
                if (product.ImageFile != null)
                {
                    string uploadDir = Path.Combine(_env.WebRootPath, "Image/product");
                    if (!Directory.Exists(uploadDir))
                        Directory.CreateDirectory(uploadDir);

                    if (!string.IsNullOrEmpty(existingProduct.ImagePath))
                    {
                        string oldImagePath = Path.Combine(_env.WebRootPath, existingProduct.ImagePath.TrimStart('/'));
                        if (System.IO.File.Exists(oldImagePath))
                            System.IO.File.Delete(oldImagePath);
                    }

                    string uniqueName = Guid.NewGuid().ToString() + Path.GetExtension(product.ImageFile.FileName);
                    string filePath = Path.Combine(uploadDir, uniqueName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await product.ImageFile.CopyToAsync(stream);
                    }
                    existingProduct.ImagePath = "/Image/product/" + uniqueName;
                }

                // Update basic fields
                existingProduct.Name = product.Name;
                existingProduct.Price = product.Price;
                existingProduct.Cost = product.Cost;
                existingProduct.UnitId = product.UnitId;
                existingProduct.ItemTypeId = product.ItemTypeId;
                existingProduct.Note = product.Note;

                // Calculate difference in Qty
                int oldQty = existingProduct.Purchases?.Sum(p => p.Quantity) ?? 0;
                int diff = product.Qty - oldQty;

                if (diff != 0)
                {
                    // If there’s an existing purchase, adjust the first one
                    var firstPurchase = existingProduct.Purchases.FirstOrDefault();
                    if (firstPurchase != null)
                    {
                        firstPurchase.Quantity += diff;
                        _context.Purchases.Update(firstPurchase);
                    }
                    else
                    {
                        // Or create a new purchase record to match the new Qty
                        _context.Purchases.Add(new Purchase
                        {
                            ProductId = existingProduct.Id,
                            Quantity = diff,
                            PurchaseDate = DateTime.Now
                        });
                    }
                }

                existingProduct.Qty = product.Qty; // keep product quantity updated
                _context.Update(existingProduct);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Product and purchase quantities updated successfully!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.ItemTypes = _context.ItemTypes.ToList();
            ViewBag.Units = _context.Units.ToList();
            return View(product);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
            {
                TempData["ErrorMessage"] = "Product not found!";
                return RedirectToAction(nameof(Index));
            }

            // Delete old image if it exists
            if (!string.IsNullOrEmpty(product.ImagePath))
            {
                string oldImagePath = Path.Combine(_env.WebRootPath, product.ImagePath.TrimStart('/'));
                if (System.IO.File.Exists(oldImagePath))
                {
                    System.IO.File.Delete(oldImagePath);
                }
            }

            _context.Products.Remove(product); // Explicitly use DbSet
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Product deleted successfully!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Detail(int id)
        {
            var product = await _context.Products
                .Include(p => p.ItemType)
                .Include(p => p.Unit)
                .Include(p=>p.Purchases)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
                return NotFound();

            return PartialView("Detail", product); // ✅ Use PartialView for a single item
        }


    }
}
