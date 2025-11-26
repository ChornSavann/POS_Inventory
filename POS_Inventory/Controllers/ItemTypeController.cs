using Microsoft.AspNetCore.Mvc;
using POS_Inventory.Data;
using POS_Inventory.Models;

namespace POS_Inventory.Controllers
{
    public class ItemTypeController : Controller
    {
        private readonly AppDbContext _context;
        public ItemTypeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var itemtype = _context.ItemTypes.ToList();
            return View(itemtype);
        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ItemType itemtypes)
        {
            if (ModelState.IsValid)
            {
                _context.ItemTypes.Add(itemtypes);
                _context.SaveChanges();

                TempData["SuccessMessage"] = "Item created successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(itemtypes);
        }

        public IActionResult Edit(int id)
        {
            var itemtype=_context.ItemTypes.Find(id);
            return View(itemtype);
        }

        [HttpPost]
        public IActionResult Edit(ItemType itemtypes)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _context.ItemTypes.Update(itemtypes);
                    _context.SaveChanges();

                    TempData["SuccessMessage"] = "Item Updated successfully..!";
                    return RedirectToAction(nameof(Index));
                }
                return View(itemtypes);
            }
            catch(Exception ex)
            {
                return Ok(new
                {
                    ex.Message 
                });
            }
          
        }

        public IActionResult Delete(int id)
        {
            try
            {
                var itemtypes = _context.ItemTypes.Find(id);
                if (itemtypes == null) 
                { return NotFound(); }
                else if(id != itemtypes.Id)
                {
                    return NotFound();
                }
                else
                {
                    _context.ItemTypes.Remove(itemtypes);
                    _context.SaveChanges();
                    TempData["SuccessMessage"] = "Item Delete successfully..!";
                    return RedirectToAction(nameof(Index));
                }
               
            }
            catch (Exception ex)
            {
                return Ok(new
                {
                    ex.Message
                });
            }
        }
    }
}
