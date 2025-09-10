using dotnet_book_project.Data;
using dotnet_book_project.Dtos;
using dotnet_book_project.Models;
using Microsoft.EntityFrameworkCore;

namespace dotnet_book_project.Services;

public class BookService : IBookService
{
    private readonly AppDbContext _db;

    public BookService(AppDbContext db)
    {
        _db = db;
    }
    
    // CREATE ===============================================================
    public async Task<Book> CreateAsync(BookDtos.CreateBookDto dto)
    {
        var title = dto.Title;

        if (await _db.Books.AnyAsync(b => b.Title == title))
        {
            throw new InvalidOperationException($"Book {title} already exists");
        }

        var book = new Book
        {
            Title = title,
            CategoryId = dto.CategoryId
        };
        
        _db.Books.Add(book);
        await _db.SaveChangesAsync();
        
        return book;
    }
    
    // GET ===============================================================
    public Task<List<Book>> GetAllAsync()
    {
        return _db.Books.AsNoTracking().ToListAsync();
    }

    public async Task<Book?> GetByIdAsync(int id)
    {
        return await _db.Books.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id);
    }
    
    // UPDATE ===============================================================
    public async Task<Book?> UpdateAsync(int id, BookDtos.UpdateBookDto dto)
    {
        var book = await _db.Books.FindAsync(id);
        if (book is null) return null;
        
        var title = dto.Title;
        
        var titleTaken = await _db.Books.AnyAsync(b => b.Title == title);

        if (titleTaken)
        {
            throw new InvalidOperationException($"Book {title} already exists");
        }
        
        book.Title = dto.Title;
        book.CategoryId = dto.CategoryId;
        
        await _db.SaveChangesAsync();
        return book;
    }
    
    // DELETE ===============================================================
    public async Task<bool> DeleteAsync(int id)
    {
        var book = await _db.Books.FindAsync(id);
        if (book is null) return true;
        
        _db.Books.Remove(book);
        await _db.SaveChangesAsync();

        return true;
    }
}