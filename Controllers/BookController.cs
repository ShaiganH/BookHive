using BookHive.Data;
using BookHive.Models;
using BookHive.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookHive.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookController: ControllerBase
{
    private readonly IBookService _bookService;
    public BookController( IBookService bookService)
    {
        _bookService = bookService;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Book book)
    {
        await _bookService.CreateBook(book);
        return CreatedAtAction(nameof(GetById), new { id = book.Id }, book);
    }

    [HttpGet]
    public async Task<IActionResult> GetBooks([FromQuery] BookQueryParameters query)
    {
        var books = await _bookService.GetAllBooks(query);
        return Ok(books);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var book = await _bookService.GetById(id);
        if (book == null)
        {
            return NotFound();
        }
        return Ok(book);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Book book)
    {
        if (id != book.Id) return BadRequest("ID mismatch");

        var result = await _bookService.UpdateBook(id,book);
        if (!result)        {
            return NotFound();
        }
        
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _bookService.DeleteBook(id);
        if (!result)        {
            return NotFound();
        }
        return NoContent();
    }
    }