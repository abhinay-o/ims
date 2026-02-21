using ManualAuthProject.Data;
using ManualAuthProject.Models;
using Microsoft.AspNetCore.Mvc;

namespace ManualAuthProject.Controllers
{
    public class BaseController : Controller
    {
        protected readonly ApplicationDbContext _context;

        public BaseController(ApplicationDbContext context)
        {
            _context = context;
        }

        // protected taaki child controllers ise call kar sakein
        protected void LogActivity(string action, string entity, string id, string description)
        {
            var log = new AuditLog
            {
                UserId = User.Identity?.Name ?? "System", // Requirement: User ID log karna 
                Action = action,
                EntityName = entity,
                EntityId = id,
                Changes = description,
             Timestamp = DateTime.Now // Requirement: Date & Time log karna 
            };
            _context.AuditLogs.Add(log);
            _context.SaveChanges();
        }
    }
}