using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using POS_Inventory.Data;
using POS_Inventory.Models;
using System;
using System.Linq;

namespace POS_Inventory.Controllers
{
    public class UnitController : Controller
    {
        private readonly AppDbContext _context;

        public UnitController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Index
        public async Task<IActionResult> Index()
        {
            var units = await _context.Units
                .Include(u => u.BaseUnit) // navigation property
                .Where(u => !u.IsDelete)
                .ToListAsync();

            return View(units);
        }


        // GET: Create
        [HttpGet]
        [HttpGet]
        public IActionResult Create()
        {
            // Only units that are not deleted
            //ViewBag.BaseUnits = new SelectList(
            //    _context.Units
            //        .Where(u => !u.IsDelete)
            //        .ToList(),
            //    "Id", "Name"
            //);
            ViewBag.BaseUnits=_context.Units.ToList();

            return View();
        }


        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task< IActionResult> Create(Units unit)
        {
            if (ModelState.IsValid)
            {
                unit.CreatedAt = DateTime.Now;
                unit.UpdatedAt = DateTime.Now;

                if (!unit.BaseUnitId.HasValue)
                {
                    unit.Operation = null;
                    unit.OperationValue = null;
                }

                await _context.Units.AddAsync(unit);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Unit created successfully!";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.BaseUnits = _context.Units.ToList();

            return View(unit);
        }

        // GET: Edit
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var unit = _context.Units.Find(id);
            if (unit == null) return NotFound();
            ViewBag.BaseUnits = _context.Units.ToList();

            return View(unit);
        }

        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Units unit)
        {
            if (ModelState.IsValid)
            {
                unit.UpdatedAt = DateTime.Now;

                if (!unit.BaseUnitId.HasValue)
                {
                    unit.Operation = null;
                    unit.OperationValue = null;
                }

                _context.Units.Update(unit);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Unit updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.BaseUnits = _context.Units.ToList();

            return View(unit);
        }

        // GET: Delete
        public IActionResult Delete(int id)
        {
            var unit = _context.Units.Find(id);
            if (unit == null) return NotFound();

            unit.IsDelete = true;
            unit.UpdatedAt = DateTime.Now;

            _context.SaveChanges();
            TempData["SuccessMessage"] = "Unit deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}
