using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmployeesManagement.Data;
using EmployeesManagement.Models;

namespace EmployeesManagement.Controllers
{
    public class SectionsController : Controller
    {

        private readonly ApplicationDbContext _context;
        public SectionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var listacargos2 = await _context.Sections.ToListAsync();
            var listacargos = await _context.Sections.OrderBy(e => e.Cargo).ToListAsync();
            return View(listacargos);
        }

        // GET: /Sections/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Sections/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Section section)
        {
            if (ModelState.IsValid)
        {
            _context.Add(section);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
            return View(section);
        }

        // GET: /Sections/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
        if (id == null) return NotFound();
        var cargo = await _context.Sections.FindAsync(id);
        if (cargo == null) return NotFound();
        return View(cargo);
        }

        // POST: /Sections/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Section cargo)
        {
            if (id != cargo.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(cargo);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cargo);
        }

        // GET: /Sections/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var cargo = await _context.Sections.FirstOrDefaultAsync(m => m.Id == id);
            if (cargo == null) return NotFound();
            return View(cargo);
        }

        // POST: /Sections/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cargo = await _context.Sections.FindAsync(id);
            if (cargo != null)
            {
                _context.Sections.Remove(cargo);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}