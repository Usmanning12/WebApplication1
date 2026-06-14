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
        public async Task<IActionResult> Index(string searchString, ApplicationStatus? statusFilter)
        {
            var applications = from a in _context.Applications
                select a;

            // Search
            if (!string.IsNullOrEmpty(searchString))
            {
                applications = applications.Where(a => a.Company.Contains(searchString));
            }

            // Filter
            if (statusFilter.HasValue)
            {
                applications = applications.Where(a => a.Status == statusFilter);
            }

            // 📊 DASHBOARD STATS
            ViewBag.Total = _context.Applications.Count();
            ViewBag.Applied = _context.Applications.Count(a => a.Status == ApplicationStatus.Applied);
            ViewBag.Interviewing = _context.Applications.Count(a => a.Status == ApplicationStatus.Interviewing);
            ViewBag.Offers = _context.Applications.Count(a => a.Status == ApplicationStatus.Offer);
            ViewBag.Rejected = _context.Applications.Count(a => a.Status == ApplicationStatus.Rejected);

            return View(await applications.ToListAsync());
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
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Application application)
        {
            if (ModelState.IsValid)
            {
                application.AppliedDate = DateTime.UtcNow;
                application.Status = ApplicationStatus.Applied;

                _context.Add(application);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(application);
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

        
        
            public async Task<IActionResult> Delete(int? id)
            {
                if (id == null)
                {
                    return NotFound();
                }

                var application = await _context.Applications
                    .FirstOrDefaultAsync(m => m.Id == id);

                if (application == null)
                {
                    return NotFound();
                }

                return View(application);
            }
            
            [HttpPost, ActionName("Delete")]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> DeleteConfirmed(int id)
            {
                var application = await _context.Applications.FindAsync(id);

                if (application != null)
                {
                    _context.Applications.Remove(application);
                    await _context.SaveChangesAsync();
                }

                return RedirectToAction(nameof(Index));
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