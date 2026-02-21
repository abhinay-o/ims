using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ManualAuthProject.Data;
using ManualAuthProject.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace ManualAuthProject.Controllers
{
    [Authorize]
    public class AssetAllotmentController : Controller
    {
        private readonly ApplicationDbContext _context;
        public AssetAllotmentController(ApplicationDbContext context) { _context = context; }

        public IActionResult Index()
        {
            return View(_context.AssetAllotments.Include(a => a.Asset).Include(a => a.Department).ToList());
        }

        [HttpGet]
        public IActionResult Create(int? assetId)
        {
            var availableAssets = _context.Assets.Where(a => a.AvailableQuantity > 0).ToList();
            ViewBag.AssetId = new SelectList(availableAssets, "Id", "UniqueAssetId", assetId);
            ViewBag.DepartmentId = new SelectList(_context.Departments.Where(d => d.Name != "Headquarters"), "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(AssetAllotment allotment)
        {
            if (ModelState.IsValid)
            {
                var asset = _context.Assets.Find(allotment.AssetId);
                if (asset != null)
                {
                    if (allotment.QuantityToAllot > asset.AvailableQuantity)
                    {
                        ModelState.AddModelError("", $"Stock kam hai! Sirf {asset.AvailableQuantity} bache hain.");
                        ViewBag.AssetId = new SelectList(_context.Assets.Where(a => a.AvailableQuantity > 0), "Id", "UniqueAssetId", allotment.AssetId);
                        ViewBag.DepartmentId = new SelectList(_context.Departments.Where(d => d.Name != "Headquarters"), "Id", "Name");
                        return View(allotment);
                    }

                    asset.AvailableQuantity -= allotment.QuantityToAllot;
                    asset.Status = (asset.AssetType == "Unique") ? "Distributed" : (asset.AvailableQuantity == 0 ? "Out-of-Stock" : asset.Status);

                    allotment.IsReturned = false;
                    _context.AssetAllotments.Add(allotment);
                    _context.Assets.Update(asset);
                    _context.SaveChanges();
                    return RedirectToAction("Index");
                }
            }
            return View(allotment);
        }

        [HttpPost]
        public IActionResult ReturnAsset(int allotmentId)
        {
            var allotment = _context.AssetAllotments.Include(a => a.Asset).FirstOrDefault(a => a.Id == allotmentId);
            var hq = _context.Departments.FirstOrDefault(d => d.Name == "Headquarters");

            if (allotment != null && hq != null && !allotment.IsReturned)
            {
                if (allotment.Asset != null)
                {
                    allotment.Asset.AvailableQuantity += allotment.QuantityToAllot;
                    allotment.Asset.Status = "In-Stock";
                    allotment.Asset.DepartmentId = hq.Id;
                }
                allotment.IsReturned = true;
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}