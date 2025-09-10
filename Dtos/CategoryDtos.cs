using System.ComponentModel.DataAnnotations;

namespace dotnet_book_project.Dtos;

public class CategoryDtos
{
    public record CreateCategoryDto(
        [Required, MaxLength(50)] string Name
    );
    
    public record UpdateCategoryDto(
        [Required, MaxLength(50)] string Name
    );

    public record CategoryResponseDto(
        int Id,
        string Name,
        DateTime CreatedAt
    );
}