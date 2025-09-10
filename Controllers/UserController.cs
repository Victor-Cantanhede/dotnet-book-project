using dotnet_book_project.Dtos;
using dotnet_book_project.Services;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_book_project.Controllers;


[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserService _users;

    public UserController(IUserService users)
    {
        _users = users;
    }
    
    
    // GET: api/User
    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserDtos.UserResponseDto>>> GetAll()
    {
        var list = await _users.GetAllAsync();
        var result = list.Select(u => new UserDtos.UserResponseDto(
            u.Id,
            u.Name,
            u.Email,
            u.CreatedAt
        ));
        
        return Ok(result);
    }
    
    
    // GET: api/User/:id
    [HttpGet("{id}")]
    public async Task<ActionResult<UserDtos.UserResponseDto>> GetById(int id)
    {
        var user = await _users.GetByIdAsync(id);
        if (user is null) return NotFound();

        return Ok(new UserDtos.UserResponseDto(
            user.Id,
            user.Name,
            user.Email,
            user.CreatedAt
        ));
    }
    
    
    // POST: api/User
    [HttpPost]
    public async Task<ActionResult<UserDtos.UserResponseDto>> Create([FromBody] UserDtos.CreateUserDto dto)
    {
        try
        {
            var user = await _users.CreateAsync(dto);
            var response = new UserDtos.UserResponseDto(
                user.Id,
                user.Name,
                user.Email,
                user.CreatedAt
            );
            return CreatedAtAction(nameof(GetById), new { id = user.Id }, response);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }
    
    
    // PUT: api/User/:id
    [HttpPut("{id}")]
    public async Task<ActionResult<UserDtos.UserResponseDto>> Update(int id, [FromBody] UserDtos.UpdateUserDto dto)
    {
        try
        {
            var user = await _users.UpdateAsync(id, dto);
            if (user is null) return NotFound();

            var response = new UserDtos.UserResponseDto(
                user.Id,
                user.Name,
                user.Email,
                user.CreatedAt
            );
            return Ok(response);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
    }

    
    // DELETE: api/User/:id
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var ok = await _users.DeleteAsync(id);
        if (!ok) return NotFound();
        
        return NoContent();
    }
}