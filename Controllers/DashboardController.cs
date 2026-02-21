using ManualAuthProject.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace ManualAuthProject.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        public DashboardController(ApplicationDbContext context) { _context = context; }

        public IActionResult Index()
        {
            // 1. Basic Stats (Pillar 3 Compliance)
            ViewBag.TotalAssets = _context.Assets.Sum(a => a.TotalQuantity);
            ViewBag.StockAtHQ = _context.Assets.Sum(a => a.AvailableQuantity);

            ViewBag.DistributedAssets = _context.Assets.AsEnumerable().Sum(a => a.TotalQuantity - a.AvailableQuantity);


            var categoryStats = _context.Assets
                  .Include(a => a.Category)
                  .GroupBy(a => a.Category != null ? a.Category.Name : "Uncategorized")
                  .Select(g => new {
                      CategoryName = g.Key ?? "Uncategorized",
                      Count = g.Sum(a => a.TotalQuantity)
                  }).ToList();

            ViewBag.CategoryLabels = categoryStats.Select(x => x.CategoryName).ToArray();
            ViewBag.CategoryCounts = categoryStats.Select(x => x.Count).ToArray();

            var lowStockItems = _context.Assets
        .Include(a => a.Category)
        .Where(a => a.AvailableQuantity <= 10)
        .OrderBy(a => a.AvailableQuantity)
        .Select(a => new {
            a.Name,
            a.AvailableQuantity,
            Category = a.Category != null ? a.Category.Name : "General"
        })
        .ToList();

            ViewBag.LowStockItems = lowStockItems;

            return View();
        }
    }
}