using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace dotnet_book_project.Models;

[Index(nameof(Email), IsUnique = true)]
public class User
{
    public int Id { get; set; }
    
    [Required, MaxLength(100)]
    public string Name { get; set; } = null!;
    
    [Required, EmailAddress, MaxLength(200)]
    public string Email { get; set; } = null!;
    
    [Required]
    public string Password { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}