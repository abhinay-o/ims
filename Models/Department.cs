using System.ComponentModel.DataAnnotations;

namespace ManualAuthProject.Models
{
    public class Department
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty; // Example: Headquarters, Field Unit 
    }
}