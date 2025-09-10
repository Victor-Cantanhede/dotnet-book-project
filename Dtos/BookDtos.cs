using System.ComponentModel.DataAnnotations;

namespace dotnet_book_project.Dtos;

public class BookDtos
{
    public record CreateBookDto(
        [Required] int CategoryId,
        [Required, MaxLength(100)] string Title
    );

    public record UpdateBookDto(
        [Required] int CategoryId,
        [Required, MaxLength(100)] string Title
    );

    public record BookResponseDto(
        int Id,
        int CategoryId,
        string Title,
        DateTime CreatedAt
    );
}