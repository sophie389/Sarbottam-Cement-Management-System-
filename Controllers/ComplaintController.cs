using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sarbottam_Cement_Managment_System.Data;
using Sarbottam_Cement_Managment_System.Models;

namespace Sarbottam_Cement_Managment_System.Controllers
{
    public class ComplaintController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ComplaintController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var complaints = await _context.Complaints.OrderByDescending(c => c.SubmittedDate).ToListAsync();
            return View(complaints);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CustomerName,ContactInfo,Subject,Description")] Complaint complaint)
        {
            if (ModelState.IsValid)
            {
                complaint.SubmittedDate = DateTime.UtcNow;
                complaint.Status = "Open";
                _context.Add(complaint);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Customer complaint has been logged successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(complaint);
        }
        
        [HttpPost]
        public async Task<IActionResult> Resolve(int id, string remarks)
        {
            var complaint = await _context.Complaints.FindAsync(id);
            if (complaint != null)
            {
                complaint.Status = "Resolved";
                complaint.ResolutionRemarks = remarks;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Complaint #{id} has been resolved successfully.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
