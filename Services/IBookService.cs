using dotnet_book_project.Dtos;
using dotnet_book_project.Models;

namespace dotnet_book_project.Services;

public interface IBookService
{
    Task<Book> CreateAsync(BookDtos.CreateBookDto dot);
    Task<List<Book>> GetAllAsync();
    Task<Book?> GetByIdAsync(int id);
    Task<Book?> UpdateAsync(int id, BookDtos.UpdateBookDto dto);
    Task<bool> DeleteAsync(int id);
}