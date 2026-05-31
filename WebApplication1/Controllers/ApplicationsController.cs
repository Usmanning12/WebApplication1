using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class ApplicationsController : Controller

    {
        private readonly ApplicationDbContext _context;

        public ApplicationsController(
            ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var applications = _context.Applications.ToList();
            return View(applications);
        }
        
        public IActionResult Create()
        {
            return View();
        }
        
        [HttpPost]
        public IActionResult Create(Application application)
        {
            _context.Applications.Add(application);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        
    }
}
