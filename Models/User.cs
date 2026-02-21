using System.ComponentModel.DataAnnotations;

namespace ManualAuthProject.Models;

public class User
{
    [Key] // Isse ye Primary Key ban jayegi
    public int Id { get; set; }

    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
    public string Role { get; set; } = "User";
}