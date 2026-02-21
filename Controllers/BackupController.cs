using ManualAuthProject.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ManualAuthProject.Controllers
{
    [Authorize(Roles = "Admin")] // Sirf Admin backup le sake
    public class BackupController : BaseController
    {
        public BackupController(ApplicationDbContext context) : base(context) { }

        public IActionResult Index() => View();

        [HttpPost]
        public async Task<IActionResult> DownloadBackup()
        {
            try
            {
                var connectionString = _context.Database.GetConnectionString();
                var builder = new SqlConnectionStringBuilder(connectionString);
                string databaseName = builder.InitialCatalog;

                // Temporary path jahan backup save hoga
                string backupPath = Path.Combine(Path.GetTempPath(), $"{databaseName}_Backup_{DateTime.Now:yyyyMMddHHmmss}.bak");

                // SQL Command for Backup
                string sqlCommand = $"BACKUP DATABASE [{databaseName}] TO DISK = '{backupPath}' WITH FORMAT, MEDIANAME = 'IMS_Backup', NAME = 'Full Backup of {databaseName}';";

                using (var connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    using (var command = new SqlCommand(sqlCommand, connection))
                    {
                        await command.ExecuteNonQueryAsync();
                    }
                }

                // File ko byte array mein read karke download karwana
                byte[] fileBytes = await System.IO.File.ReadAllBytesAsync(backupPath);

                // Pillar 2: Activity ko log karein
                LogActivity("Backup", "Database", "N/A", "Admin ne full database backup download kiya.");

                // Temporary file delete karna
                System.IO.File.Delete(backupPath);

                return File(fileBytes, "application/octet-stream", $"{databaseName}_Backup.bak");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Backup fail hua: " + ex.Message;
                return RedirectToAction("Index");
            }
        }
    }
}