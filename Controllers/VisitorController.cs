using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sarbottam_Cement_Managment_System.Data;
using Sarbottam_Cement_Managment_System.Models;

namespace Sarbottam_Cement_Managment_System.Controllers
{
    public class VisitorController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VisitorController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var visitors = await _context.Visitors.OrderByDescending(v => v.EntryTime).ToListAsync();
            return View(visitors);
        }

        public IActionResult Create()
        {
            var visitor = new Visitor
            {
                EntryTime = new DateTime(2025, 11, 27, 10, 0, 0)
            };
            return View(visitor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Phone,Purpose,MeetingWith,EntryTime")] Visitor visitor)
        {
            if (ModelState.IsValid)
            {
                if (visitor.EntryTime == default)
                {
                    visitor.EntryTime = new DateTime(2025, 11, 27, 10, 0, 0);
                }
                visitor.Status = "Pending";
                _context.Add(visitor);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Appointment for {visitor.Name} logged successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(visitor);
        }

        [HttpPost]
        public async Task<IActionResult> Approve(int id)
        {
            var visitor = await _context.Visitors.FindAsync(id);
            if (visitor != null)
            {
                visitor.Status = "Approved";
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Appointment for {visitor.Name} approved successfully!";
            }
            return RedirectToAction(nameof(Index));
        }
        
        [HttpPost]
        public async Task<IActionResult> MarkExit(int id)
        {
            var visitor = await _context.Visitors.FindAsync(id);
            if (visitor != null)
            {
                visitor.Status = "Exited";
                visitor.ExitTime = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Visitor {visitor.Name} exit marked successfully.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
