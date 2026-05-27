using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sarbottam_Cement_Managment_System.Data;

namespace Sarbottam_Cement_Managment_System.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Dashboard()
        {
            ViewBag.TotalEmployees = await _context.Employees.CountAsync();
            ViewBag.OpenComplaints = await _context.Complaints.CountAsync(c => c.Status == "Open");
            
            // Hardcoded to Nov 27, 2025 as requested
            var targetDate = new DateTime(2025, 11, 27).Date;
            ViewBag.TotalVisitorsToday = await _context.Visitors.CountAsync(v => v.EntryTime.Date == targetDate);
            
            var products = await _context.Products.ToListAsync();
            ViewBag.StockLabels = products.Select(p => p.Name).ToArray();
            ViewBag.StockData = products.Select(p => p.AvailableStock).ToArray();

            return View();
        }
    }
}
