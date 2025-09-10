using dotnet_book_project.Dtos;
using dotnet_book_project.Models;

namespace dotnet_book_project.Services;

public interface IUserService
{
    Task<User> CreateAsync(UserDtos.CreateUserDto dto);
    
    Task<List<User>> GetAllAsync();
    
    Task<User?> GetByIdAsync(int id);
    
    Task<User?> UpdateAsync(int id, UserDtos.UpdateUserDto dto);
    
    Task<bool> DeleteAsync(int id);
}