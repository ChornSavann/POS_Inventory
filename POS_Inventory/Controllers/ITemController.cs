using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using POS_Inventory.Data;
using POS_Inventory.Models;

namespace POS_Inventory.Controllers
{
    public class ITemController : Controller
    {
        private readonly AppDbContext _context;
        public ITemController(AppDbContext context)
        {
            _context = context;
        }



        public IActionResult Index()
        {
            // Load items including related ItemType and Unit
            var items = _context.Items
                .Include(i => i.Type)
                .Include(i => i.Unit)
                .ToList();

            return View(items);
        }

        //public IActionResult Create(Product model)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        // បញ្ចូលទិន្នន័យទៅ Database
        //        TempData["success"] = "Product created successfully!";
        //        return RedirectToAction("Index");
        //    }
        //    TempData["error"] = "Something went wrong.";
        //    return View(model);
        //}

        public IActionResult Create()
        {
            // Ensure lists exist
            ViewBag.ItemTypes = _context.ItemTypes.Select(
                x => new { x.Id, x.ItemtypeName }).ToList();
            ViewBag.Units = _context.Units.Select(
                x => new { x.Id, x.Name }).ToList();

            // Always pass a new Item instance to View
            return View(new Item());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Item items)
        {
            ViewBag.ItemTypes = _context.ItemTypes
                    .Select(x => new { x.Id, x.ItemtypeName })
                    .ToList();
            ViewBag.Units = _context.Units
                .Select(x => new { x.Id, x.Name })
                .ToList();
            if (items == null)
            {
                return NotFound();
            }
           
            if (ModelState.IsValid)
            {
                _context.Items.Add(items);
                _context.SaveChanges();
                //TempData["SuccessMessage"] = "Item created successfully...!";
                TempData["success"] = "Product created successfully!";
                return RedirectToAction(nameof(Index));
            }
            TempData["error"] = "Something went wrong.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var item = _context.Items.Find(id);
            ViewBag.ItemTypes = _context.ItemTypes
                   .Select(x => new { x.Id, x.ItemtypeName })
                   .ToList();
            ViewBag.Units = _context.Units
                .Select(x => new { x.Id, x.Name })
                .ToList();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Item item)
        {
            if (item == null)
            {
                return NotFound();
            }

            // Repopulate dropdowns for validation failure
            ViewBag.ItemTypes = _context.ItemTypes
                .Select(x => new { x.Id, x.ItemtypeName })
                .ToList();

            ViewBag.Units = _context.Units
                .Select(x => new { x.Id, x.Name })
                .ToList();

            if (ModelState.IsValid)
            {
                _context.Items.Update(item);
                _context.SaveChanges();
                TempData["success"] = "Item updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            TempData["error"] = "Something went wrong.";
            return View(item);
        }

        public IActionResult Delete(int id)
        {
            var item = _context.Items.Find(id);
            if (item == null)
            {
                return NotFound();
            }

            // Optional: ទាញតារាងសម្រាប់បង្ហាញក្នុង View (ប្រសិនបើចង់បង្ហាញទិន្នន័យមុនលុប)
            ViewBag.ItemTypes = _context.ItemTypes
                .Select(x => new { x.Id, x.ItemtypeName })
                .ToList();

            ViewBag.Units = _context.Units
                .Select(x => new { x.Id, x.Name })
                .ToList();

            // ប្រើ Valid state (គ្មាន ModelState នៅទីនេះក៏មិនបាច់)
            _context.Items.Remove(item);
            _context.SaveChanges();

            TempData["success"] = "Item deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
 

    }
}
