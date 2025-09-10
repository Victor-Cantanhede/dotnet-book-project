using dotnet_book_project.Data;
using dotnet_book_project.Dtos;
using dotnet_book_project.Services;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_book_project.Controllers;


[ApiController]
[Route("api/[controller]")]
public class CategoryController : ControllerBase
{
    private readonly ICategoryService _categories;

    public CategoryController(ICategoryService categories)
    {
        _categories = categories;
    }
    
    
    // GET: api/Category
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoryDtos.CategoryResponseDto>>> GetAll()
    {
        var list = await _categories.GetAllAsync();
        return Ok(list);
    }
    
    
    // GET: api/Category/:id
    [HttpGet("{id}")]
    public async Task<ActionResult<CategoryDtos.CategoryResponseDto>> GetById(int id)
    {
        var category = await _categories.GetByIdAsync(id);
        if (category is null) return NotFound();
        
        return Ok(category);
    }
    
    
    // POST: api/Category
    [HttpPost]
    public async Task<ActionResult<CategoryDtos.CategoryResponseDto>> Create([FromBody] CategoryDtos.CreateCategoryDto dto)
    {
        try
        {
            var category = await _categories.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = category.Id }, category);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }
    
    
    // PUT: api/Category/:id
    [HttpPut("{id}")]
    public async Task<ActionResult<CategoryDtos.CategoryResponseDto>> Update(int id, [FromBody] CategoryDtos.UpdateCategoryDto dto)
    {
        try
        {
            var category = await _categories.UpdateAsync(id, dto);
            if (category is null) return NotFound();

            return Ok(category);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
    }
    
    
    // DELETE: api/Category/:id
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var ok = await _categories.DeleteAsync(id);
        if (!ok) return NotFound();
        
        return NoContent();
    }
}