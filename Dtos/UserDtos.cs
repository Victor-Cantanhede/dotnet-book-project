using System.ComponentModel.DataAnnotations;

namespace dotnet_book_project.Dtos;

public class UserDtos
{
    public record CreateUserDto(
        [Required, MaxLength(100)] string Name,
        [Required, EmailAddress, MaxLength(200)] string Email,
        [Required, MinLength(8)] string Password
    );

    public record UpdateUserDto(
        [Required, MaxLength(100)] string Name,
        [Required, EmailAddress, MaxLength(200)] string Email
    );

    public record UserResponseDto(
        int Id,
        string Name,
        string Email,
        DateTime CreatedAt
    );
}