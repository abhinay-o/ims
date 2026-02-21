using BarcodeLib;
using BarcodeStandard;
using ManualAuthProject.Data;
using ManualAuthProject.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QRCoder;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.Versioning;

namespace ManualAuthProject.Controllers
{
    [Authorize]
    // 3rd Step: Controller ko BaseController se inherit karwayein
    public class AssetController : BaseController
    {
        // Constructor mein base(context) call karna zaruri hai
        public AssetController(ApplicationDbContext context) : base(context) { }

        // 1. List View
        public IActionResult Index(string type)
        {
            var assets = _context.Assets.Include(a => a.Category).Include(a => a.Department).ToList();
            if (!string.IsNullOrEmpty(type))
            {
                assets = assets.Where(a => (string.IsNullOrEmpty(a.AssetType) ? "Unique" : a.AssetType) == type).ToList();
                ViewBag.CurrentType = type;
            }
            return View(assets);
        }

        // 2. Create Asset
        public IActionResult Create()
        {
            ViewBag.CategoryId = new SelectList(_context.Categories, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Asset asset)
        {
            if (ModelState.IsValid)
            {
                var hq = _context.Departments.FirstOrDefault(d => d.Name.Trim().ToLower() == "headquarters");

                if (hq == null)
                {
                    ModelState.AddModelError("", "Master Setup mein 'Headquarters' unit nahi mila. Please create it first.");
                    ViewBag.CategoryId = new SelectList(_context.Categories, "Id", "Name");
                    return View(asset);
                }

                asset.DepartmentId = hq.Id;
                asset.AvailableQuantity = asset.TotalQuantity;

                if (asset.AssetType == "Unique")
                {
                    asset.TotalQuantity = 1;
                    asset.AvailableQuantity = 1;
                    var lastId = _context.Assets.OrderByDescending(a => a.Id).FirstOrDefault()?.Id ?? 0;
                    asset.UniqueAssetId = $"IMS-2026-{(lastId + 1).ToString("D3")}";
                }
                else
                {
                    asset.UniqueAssetId = "BULK-" + DateTime.Now.ToString("yyyyMMdd");
                }

                _context.Assets.Add(asset);
                _context.SaveChanges();

           
                LogActivity("Create", "Asset", asset.Id.ToString(), $"Naya asset '{asset.Name}' (ID: {asset.UniqueAssetId}) register kiya gaya.");

                return RedirectToAction("Index", new { type = asset.AssetType });
            }
            ViewBag.CategoryId = new SelectList(_context.Categories, "Id", "Name");
            return View(asset);
        }

        // 3. Edit Asset
        public IActionResult Edit(int id)
        {
            var asset = _context.Assets.Find(id);
            if (asset == null) return NotFound();

            ViewBag.CategoryId = new SelectList(_context.Categories, "Id", "Name", asset.CategoryId);
            ViewBag.DepartmentId = new SelectList(_context.Departments, "Id", "Name", asset.DepartmentId);
            return View(asset);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Asset asset)
        {
            if (ModelState.IsValid)
            {
                if (asset.AssetType == "Unique") asset.TotalQuantity = 1;

                _context.Assets.Update(asset);
                _context.SaveChanges();

                LogActivity("Update", "Asset", asset.Id.ToString(), $"Asset '{asset.Name}' ki details update ki gayi.");

                return RedirectToAction(nameof(Index), new { type = asset.AssetType });
            }
            ViewBag.CategoryId = new SelectList(_context.Categories, "Id", "Name", asset.CategoryId);
            ViewBag.DepartmentId = new SelectList(_context.Departments, "Id", "Name", asset.DepartmentId);
            return View(asset);
        }

        // 4. Delete Asset (Disposal)
        public IActionResult Delete(int id)
        {
            var asset = _context.Assets.Include(a => a.Category).Include(a => a.Department).FirstOrDefault(a => a.Id == id);
            if (asset == null) return NotFound();
            return View(asset);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var asset = _context.Assets.Find(id);
            if (asset != null)
            {
                string assetName = asset.Name;
                _context.Assets.Remove(asset);
                _context.SaveChanges();

      
                LogActivity("Delete", "Asset", id.ToString(), $"Asset '{assetName}' ko system se hataya gaya (Disposal/Scrapping).");
            }
            return RedirectToAction(nameof(Index));
        }

        // --- BARCODE & QR GENERATION METHODS ---

        public IActionResult GenerateQRCode(int id)
        {
            var asset = _context.Assets.Find(id);
            if (asset == null) return NotFound();

            string assetUrl = $"{Request.Scheme}://{Request.Host}/Asset/Details/{id}";

            using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
            using (QRCodeData qrCodeData = qrGenerator.CreateQrCode(assetUrl, QRCodeGenerator.ECCLevel.H))
            using (PngByteQRCode qrCode = new PngByteQRCode(qrCodeData))
            {
                byte[] qrCodeImage = qrCode.GetGraphic(20);
                return File(qrCodeImage, "image/png");
            }
        }

        public IActionResult PrintLabel(int id)
        {
            var asset = _context.Assets
                      .Include(a => a.Category)
                      .Include(a => a.Department)
                      .FirstOrDefault(a => a.Id == id);
            if (asset == null) return NotFound();
            return View(asset);
        }

        public IActionResult Details(int id)
        {
            var asset = _context.Assets
                      .Include(a => a.Category)
                      .Include(a => a.Department)
                      .FirstOrDefault(a => a.Id == id);
            if (asset == null) return NotFound();
            return View(asset);
        }

        [SupportedOSPlatform("windows")]
        public IActionResult GenerateBarcode(int id)
        {
            var asset = _context.Assets.Find(id);
            if (asset == null) return NotFound();

            BarcodeLib.Barcode barcode = new BarcodeLib.Barcode();
            barcode.IncludeLabel = false;

            using (var img = barcode.Encode(BarcodeLib.TYPE.CODE128, asset.UniqueAssetId, Color.Black, Color.White, 300, 100))
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    img.Save(ms, ImageFormat.Png);
                    return File(ms.ToArray(), "image/png");
                }
            }
        }

        [HttpPost]
        public IActionResult MarkLost(int id, string reason)
        {
            var asset = _context.Assets.Find(id);
            if (asset == null) return NotFound();

            var exception = new ExceptionLog
            {
                AssetId = id,
                ExceptionType = "Lost Tag",
                ReportedBy = User.Identity?.Name ?? "Admin",
                Remarks = reason ?? "No reason",
                Resolution = "Awaiting Reprint"
            };

            _context.ExceptionLogs.Add(exception);
            _context.SaveChanges();

            LogActivity("Exception", "Asset", id.ToString(), $"Asset {asset.UniqueAssetId} ka tag lost mark hua."); // 
            return RedirectToAction(nameof(Index));
        }

        // 2. Reprint Logic (Requirement 10)
        public IActionResult ReprintTag(int id)
        {
            var exception = _context.ExceptionLogs.FirstOrDefault(e => e.AssetId == id && e.Resolution == "Awaiting Reprint");
            if (exception != null) { exception.Resolution = "Reprinted"; _context.SaveChanges(); }
            return RedirectToAction("PrintLabel", new { id = id }); // 
        }
    }
}