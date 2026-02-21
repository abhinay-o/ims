using System.ComponentModel.DataAnnotations;

namespace ManualAuthProject.Models
{
    public class AuditLog
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty; // Kisne change kiya 

        [Required]
        public string Action { get; set; } = string.Empty; // Create, Update, Delete [cite: 14]

        [Required]
        public string EntityName { get; set; } = string.Empty; // Table ka naam (Asset, Dept)

        public string EntityId { get; set; } = string.Empty; // Kaunsa record badla

        public string Changes { get; set; } = string.Empty; // Kya badlav hua 

        [Required]
        public DateTime Timestamp { get; set; } = DateTime.Now; // Kab hua 
    }
}