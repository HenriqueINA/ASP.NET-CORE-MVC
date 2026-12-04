using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmployeesManagement.Data;
using EmployeesManagement.Models;

namespace EmployeesManagement.Controllers
{
    public class EmployeesController : Controller
    {

        private readonly ApplicationDbContext _context;
        public EmployeesController(ApplicationDbContext context)
        {
            _context = context;
        }

        /*public IActionResult Index()
        {
            return View();
        }*/

        public async Task<IActionResult> Index()
        {
            var listaEmpregados = await _context.Employees.ToListAsync();
            return View(listaEmpregados);
        }

        // GET: /Employees/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Employees/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Employee empregado)
        {
            if (ModelState.IsValid)
        {
            _context.Add(empregado);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
            return View(empregado);
        }

        public IActionResult Sobre()
        {
            return View();
        }
    }
}