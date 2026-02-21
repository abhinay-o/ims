using ClosedXML.Excel;
using ManualAuthProject.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IO;
using System.Runtime.Versioning;

namespace ManualAuthProject.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ReportController : BaseController
    {
        public ReportController(ApplicationDbContext context) : base(context) { }

        public IActionResult Index() => View();

        [SupportedOSPlatform("windows")]
        public IActionResult ExportAssetRegister()
        {
            var assets = _context.Assets.Include(a => a.Category).Include(a => a.Department).ToList();

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Asset Register");
                var currentRow = 1;

                worksheet.Cell(currentRow, 1).Value = "Asset ID";
                worksheet.Cell(currentRow, 2).Value = "Asset Name";
                worksheet.Cell(currentRow, 3).Value = "Category";
                worksheet.Cell(currentRow, 4).Value = "Location";
                worksheet.Cell(currentRow, 5).Value = "Total Qty";
                worksheet.Cell(currentRow, 6).Value = "Available";

                var headerRange = worksheet.Range("A1:F1");
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.Black;
                headerRange.Style.Font.FontColor = XLColor.White;

                foreach (var asset in assets)
                {
                    currentRow++;
                    worksheet.Cell(currentRow, 1).Value = asset.UniqueAssetId;
                    worksheet.Cell(currentRow, 2).Value = asset.Name;
                    worksheet.Cell(currentRow, 3).Value = asset.Category?.Name ?? "N/A";
                    worksheet.Cell(currentRow, 4).Value = asset.Department?.Name ?? "HQ";
                    worksheet.Cell(currentRow, 5).Value = asset.TotalQuantity;
                    worksheet.Cell(currentRow, 6).Value = asset.AvailableQuantity;
                }

                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    LogActivity("Export", "Report", "N/A", "Master Asset Register download kiya gaya.");
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "AssetRegister.xlsx");
                }
            }
        }

        [SupportedOSPlatform("windows")]
        public IActionResult ExportMovementReport()
        {
            var movements = _context.AssetAllotments
                                    .Include(a => a.Asset)
                                    .Include(a => a.Department)
                                    .OrderByDescending(a => a.AllotmentDate)
                                    .ToList();

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Movement Report");
                var currentRow = 1;

                worksheet.Cell(currentRow, 1).Value = "Date";
                worksheet.Cell(currentRow, 2).Value = "Asset ID";
                worksheet.Cell(currentRow, 3).Value = "Asset Name";
                worksheet.Cell(currentRow, 4).Value = "Unit/Dept";
                worksheet.Cell(currentRow, 5).Value = "Qty";

                var headerRange = worksheet.Range("A1:E1");
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.BlueGray;
                headerRange.Style.Font.FontColor = XLColor.White;

                foreach (var m in movements)
                {
                    currentRow++;
                    worksheet.Cell(currentRow, 1).Value = m.AllotmentDate.ToString("dd-MMM-yyyy");
                    worksheet.Cell(currentRow, 2).Value = m.Asset?.UniqueAssetId ?? "N/A"; // Null check fix
                    worksheet.Cell(currentRow, 3).Value = m.Asset?.Name ?? "Unknown";     // Null check fix
                    worksheet.Cell(currentRow, 4).Value = m.Department?.Name ?? "N/A";
                    worksheet.Cell(currentRow, 5).Value = m.QuantityToAllot;
                }

                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    LogActivity("Export", "Report", "N/A", "Stock-Out/Movement report download ki gayi.");
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "MovementReport.xlsx");
                }
            }

        }
        [Authorize(Roles = "Admin")]
        public IActionResult ExceptionReport()
        {
            // Requirement 16: Fetching all lost/damaged tag records for audit
            var logs = _context.ExceptionLogs
                               .Include(e => e.Asset)
                               .OrderByDescending(e => e.ReportedDate)
                               .ToList();
            return View(logs);
        }
    }
}