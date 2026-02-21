using ManualAuthProject.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace ManualAuthProject.Controllers
{

    [Authorize(Roles = "Admin")] // Requirement 14: Role-based access 
    public class AuditController : Controller
    {
        private readonly ApplicationDbContext _context;
        public AuditController(ApplicationDbContext context) { _context = context; }

        public IActionResult Index()
        {
           
            var logs = _context.AuditLogs.OrderByDescending(l => l.Timestamp).ToList();
            return View(logs);
        }
    }
}
