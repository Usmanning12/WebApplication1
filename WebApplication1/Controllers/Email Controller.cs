using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Services;

namespace WebApplication1.Controllers;

public class EmailController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly GmailService _gmailService = new();
    private readonly JobStatusService _statusService = new();
    private readonly EmailParsingService _parser = new();

    public EmailController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Import()
    {
        var emails = _gmailService.GetEmails();

        foreach (var email in emails)
        {
            var app = _parser.Parse(email);

            app.Status = _statusService.GetStatus(email);
            app.DateReceived = DateTime.Now;

            _context.Applications.Add(app);
        }

        _context.SaveChanges();

        return RedirectToAction("Index", "Applications");
    }
}