using System;

namespace ManualAuthProject.Models
{
    public class ExceptionLog
    {
        public int Id { get; set; }
        public int AssetId { get; set; }
        public Asset? Asset { get; set; }

        public string ExceptionType { get; set; } = string.Empty; // e.g., "Lost Tag", "Damaged QR" 
        public string ReportedBy { get; set; } = string.Empty; // User identification 
        public DateTime ReportedDate { get; set; } = DateTime.Now; // Temporal tracking 
        public string Resolution { get; set; } = "Pending";
        public string Remarks { get; set; } = string.Empty; // Change description 
    }
}