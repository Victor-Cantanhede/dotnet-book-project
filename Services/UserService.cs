using dotnet_book_project.Data;
using dotnet_book_project.Dtos;
using dotnet_book_project.Models;
using Microsoft.EntityFrameworkCore;

namespace dotnet_book_project.Services;

public class UserService : IUserService
{
    private readonly AppDbContext _db;

    public UserService(AppDbContext db)
    {
        _db = db;
    }
    
    // CREATE ===============================================================
    public async Task<User> CreateAsync(UserDtos.CreateUserDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        if (await _db.Users.AnyAsync(u => u.Email == email))
        {
            throw new InvalidOperationException($"Email {email} is already taken");
        }

        var user = new User
        {
            Name = dto.Name,
            Email = email,
            Password = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            CreatedAt = DateTime.UtcNow
        };
        
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        
        return user;
    }
    
    // GET ===============================================================
    public Task<List<User>> GetAllAsync()
    {
        return _db.Users.AsNoTracking().ToListAsync();
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        return await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
    }
    
    // UPDATE ===============================================================
    public async Task<User?> UpdateAsync(int id, UserDtos.UpdateUserDto dto)
    {
        var user = await _db.Users.FindAsync(id);        
        if (user is null) return null;
        
        var email = dto.Email.Trim().ToLowerInvariant();
        
        var emailTaken = await _db.Users.AnyAsync(u => u.Email == email);
        
        if (emailTaken)
        {
            throw new InvalidOperationException($"Email {email} is already taken");
        }
        
        user.Name = dto.Name;
        user.Email = email;
        
        await _db.SaveChangesAsync();
        return user;
    }
    
    // DELETE ===============================================================
    public async Task<bool> DeleteAsync(int id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user is null) return true;
        
        _db.Users.Remove(user);
        await _db.SaveChangesAsync();
        
        return true;
    }
}