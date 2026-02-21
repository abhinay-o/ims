using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ManualAuthProject.Models
{
    public class Asset
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Asset Name")]
        public string Name { get; set; } = string.Empty;

        public string? UniqueAssetId { get; set; }

        [Required]
        public string AssetType { get; set; } = "Unique";

        [Required]
        public int CategoryId { get; set; }
        [ForeignKey("CategoryId")]
        public virtual Category? Category { get; set; }

        [Required]
        public int DepartmentId { get; set; } // Current Location 
        [ForeignKey("DepartmentId")]
        public virtual Department? Department { get; set; }

        [Required]
        public int TotalQuantity { get; set; } = 1;

        public int AvailableQuantity { get; set; }

        [DataType(DataType.Date)]
        public DateTime WarrantyExpiry { get; set; }

        public string Status { get; set; } = "In-Stock";
    }
}