using ManualAuthProject.Data;
using ManualAuthProject.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ManualAuthProject.Controllers
{
    [Authorize(Roles = "Admin")] // Sirf Admin hi users manage kar payega
    public class UserController : Controller
    {
        private readonly ApplicationDbContext _context;
        public UserController(ApplicationDbContext context) { _context = context; }

        public IActionResult Index() => View(_context.Users.ToList());

        public IActionResult Create()
        {
       
            ViewBag.Roles = new List<string> { "Admin", "Headquarters", "Office Unit", "Field Unit", "Auditor" };
            return View();
        }

        [HttpPost]
        public IActionResult Create(User user)
        {
            if (ModelState.IsValid)
            {
                _context.Users.Add(user);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(user);
        }
    }
}
