using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sarbottam_Cement_Managment_System.Data;

namespace Sarbottam_Cement_Managment_System.Controllers
{
    public class InventoryController : Controller
    {
        private readonly ApplicationDbContext _context;

        public InventoryController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _context.Products.ToListAsync();
            return View(products);
        }

        public async Task<IActionResult> RawMaterials()
        {
            var materials = await _context.RawMaterials.ToListAsync();
            return View(materials);
        }
    }
}
