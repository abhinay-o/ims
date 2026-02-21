using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ManualAuthProject.Models
{
    public class AssetAllotment
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int AssetId { get; set; }
        [ForeignKey("AssetId")]
        public virtual Asset? Asset { get; set; }

        [Required]
        public string AllotmentType { get; set; } = "Office-Level";

        public DateTime AllotmentDate { get; set; } = DateTime.Now;

        [Required]
        public string IssuedTo { get; set; } = string.Empty;

        [Required]
        public int DepartmentId { get; set; }
        [ForeignKey("DepartmentId")]
        public virtual Department? Department { get; set; }

        [Required]
        public DateTime IssueDate { get; set; } = DateTime.Now;

        public DateTime? ReturnDate { get; set; }

        public string Remarks { get; set; } = string.Empty;

        [Required]
        public bool IsReturned { get; set; } = false;

        [Required]
        public int QuantityToAllot { get; set; } = 1; //
    }
}