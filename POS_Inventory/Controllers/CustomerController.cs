using Microsoft.AspNetCore.Mvc;
using POS_Inventory.Data;
using POS_Inventory.Models;

namespace POS_Inventory.Controllers
{
    public class CustomerController : Controller
    {
        private readonly AppDbContext _context;
        public CustomerController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var customer=_context.Customers.OrderByDescending(x=>x.Id);
            return View(customer);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult>Create(Customer customer)
        {
            if(customer == null)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
               await _context.Customers.AddAsync(customer);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Create Cutomer Successfully...";
                return RedirectToAction("Index");
            }
            return View(customer);
        }
        // GET: Customer/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null) return NotFound();
            return View(customer);
        }

        // POST: Customer/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Customer customer)
        {
            if (id != customer.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(customer);
                await _context.SaveChangesAsync();
                TempData["success"] = "Customer updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(customer);
        }

        // GET: Customer/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null) return NotFound();

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
            TempData["success"] = "Customer deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}
