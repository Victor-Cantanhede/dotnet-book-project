using dotnet_book_project.Dtos;
using dotnet_book_project.Models;
using dotnet_book_project.Services;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_book_project.Controllers;


[ApiController]
[Route("api/[controller]")]
public class BookController : ControllerBase
{
    private readonly IBookService _bookService;

    public BookController(IBookService bookService)
    {
        _bookService = bookService;
    }
    
    
    // GET: api/Book
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookDtos.BookResponseDto>>> GetAll()
    {
        var list = await _bookService.GetAllAsync();
        return Ok(list);
    }
    
    
    // GET: api/Book/:id
    [HttpGet("{id}")]
    public async Task<ActionResult<BookDtos.BookResponseDto>> GetById(int id)
    {
        var book = await _bookService.GetByIdAsync(id);
        if (book is null) return NotFound();
        
        return Ok(book);
    }
    
    
    // POST: api/Book
    [HttpPost]
    public async Task<ActionResult<BookDtos.BookResponseDto>> Create([FromBody] BookDtos.CreateBookDto dto)
    {
        try
        {
            var book = await _bookService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = book.Id }, book);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }
    
    
    // PUT: api/Book/:id
    [HttpPut("{id}")]
    public async Task<ActionResult<BookDtos.BookResponseDto>> Update(int id, [FromBody] BookDtos.UpdateBookDto dto)
    {
        try
        {
            var book = await _bookService.UpdateAsync(id, dto);
            if (book is null) return NotFound();

            return Ok(book);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
    }
    
    
    // DELETE: api/Book/:id
    [HttpDelete("{id}")]
    public async Task<ActionResult<BookDtos.BookResponseDto>> Delete(int id)
    {
        var ok = await _bookService.DeleteAsync(id);
        if (!ok) return NotFound();
        
        return NoContent();
    }
}