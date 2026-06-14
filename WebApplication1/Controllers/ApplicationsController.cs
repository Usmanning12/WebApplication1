using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class ApplicationsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ApplicationsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // READ: /Applications
        public async Task<IActionResult> Index()
        {
            var applications = await _context.Applications
                .OrderByDescending(a => a.AppliedDate)
                .ToListAsync();

            return View(applications);
        }

        // DETAILS: /Applications/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var application = await _context.Applications
                .FirstOrDefaultAsync(m => m.Id == id);

            if (application == null) return NotFound();

            return View(application);
        }

        // CREATE (GET): /Applications/Create
        public IActionResult Create()
        {
            return View();
        }

        // CREATE (POST)
        [HttpPost]
        
        
        
            public IActionResult Create(Application application)
            {
                application.AppliedDate = DateTime.Now;

                _context.Applications.Add(application);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

           

        // GET: Applications/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var application = await _context.Applications.FindAsync(id);
            if (application == null) return NotFound();

            return View(application);
        }


// POST: Applications/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Application application)
        {
            if (!ModelState.IsValid)
                return View(application);

            var existing = await _context.Applications.FindAsync(application.Id);

            if (existing == null)
                return NotFound();

            existing.Company = application.Company;
            existing.Position = application.Position;
            existing.Status = application.Status;
            existing.AppliedDate = application.AppliedDate;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete()
        {
            throw new NotImplementedException();
        }
        
        public async Task<IActionResult> Dashboard()
        {
            var data = await _context.Applications
                .GroupBy(a => a.Status)
                .Select(g => new
                {
                    Status = g.Key,
                    Count = g.Count()
                })
                .ToListAsync();

            return View(data);
        }
    }
}    