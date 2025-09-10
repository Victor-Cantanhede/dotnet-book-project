using dotnet_book_project.Data;
using dotnet_book_project.Dtos;
using dotnet_book_project.Models;
using Microsoft.EntityFrameworkCore;

namespace dotnet_book_project.Services;

public class CategoryService : ICategoryService
{
    private readonly AppDbContext _db;

    public CategoryService(AppDbContext db)
    {
        _db = db;
    }
    
    // CREATE ===============================================================
    public async Task<Category> CreateAsync(CategoryDtos.CreateCategoryDto dto)
    {
        var name = dto.Name;

        if (await _db.Categories.AnyAsync(c => c.Name == name))
        {
            throw new InvalidOperationException($"Category {name} already exists.");
        }

        var category = new Category { Name = name };
        
        _db.Categories.Add(category);
        await _db.SaveChangesAsync();
        
        return category;
    }
    
    // GET ===============================================================
    public Task<List<Category>> GetAllAsync()
    {
        return _db.Categories.AsNoTracking().ToListAsync();
    }

    public async Task<Category?> GetByIdAsync(int id)
    {
        return await _db.Categories.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
    }
    
    // UPDATE ===============================================================
    public async Task<Category?> UpdateAsync(int id, CategoryDtos.UpdateCategoryDto dto)
    {
        var category = await _db.Categories.FindAsync(id);
        if (category is null) return null;
        
        var name = dto.Name;
        
        var nameTaken = await _db.Categories.AnyAsync(c => c.Name == name);

        if (nameTaken)
        {
            throw new InvalidOperationException($"Category {name} already exists.");
        }
        
        category.Name = dto.Name;
        
        await _db.SaveChangesAsync();
        return category;
    }
    
    // DELETE ===============================================================
    public async Task<bool> DeleteAsync(int id)
    {
        var category = await _db.Categories.FindAsync(id);        
        if (category is null) return true;
        
        _db.Categories.Remove(category);
        await _db.SaveChangesAsync();
        
        return true;
    }
}