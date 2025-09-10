using dotnet_book_project.Dtos;
using dotnet_book_project.Models;

namespace dotnet_book_project.Services;

public interface ICategoryService
{
    Task<Category> CreateAsync(CategoryDtos.CreateCategoryDto dto);
    Task<List<Category>> GetAllAsync();
    Task<Category?> GetByIdAsync(int id);
    Task<Category?> UpdateAsync(int id, CategoryDtos.UpdateCategoryDto dto);
    Task<bool> DeleteAsync(int id);
}