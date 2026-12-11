using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmployeesManagement.Data;
using EmployeesManagement.Models;

namespace EmployeesManagement.Controllers
{
    public class ServicesController : Controller
    {

        private readonly ApplicationDbContext _context;
        public ServicesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var listaservicos2 = await _context.Services.ToListAsync();
            var listaservicos = await _context.Services.OrderBy(e => e.Servico).ToListAsync();
            return View(listaservicos);
        }

        // GET: /Services/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Services/Create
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

        // GET: /Services/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
        if (id == null) return NotFound();
        var servico = await _context.Services.FindAsync(id);
        if (servico == null) return NotFound();
        return View(servico);
        }

        // POST: /Services/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Section servico)
        {
            if (id != servico.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(servico);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(servico);
        }

        // GET: /Services/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var servico = await _context.Services.FirstOrDefaultAsync(m => m.Id == id);
            if (servico == null) return NotFound();
            return View(servico);
        }

        // POST: /Services/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var servico = await _context.Services.FindAsync(id);
            if (servico != null)
            {
                _context.Services.Remove(servico);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}