using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace dotnet_book_project.Models;

[Index(nameof(Title), IsUnique = true)]
public class Book
{
    public int Id { get; set; }
    
    [Required]
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    
    [Required, MaxLength(100)]
    public string Title { get; set; } = null!;    
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}