using Microsoft.AspNetCore.Mvc;
using BooksWebApi.Data;
using BooksWebApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BooksWebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BooksController : ControllerBase
{
    private readonly AppDbContext _context;

    public BooksController(AppDbContext context)
    {
        _context = context;
    }

    // LINQ Sorted List (Example)
    [HttpGet]
    public async Task<IActionResult> GetBooks()
    {
        var books = await _context.Books
            .OrderBy(b => b.Title)   // LINQ Sorting
            .ToListAsync();

        return Ok(books);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetBook(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book == null)
            return NotFound("Book not found");

        return Ok(book);
    }

    [HttpPost]
    public async Task<IActionResult> AddBook(Book book)
    {
        // Model Validation
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // Unique ISBN validation
        bool isbnExists = await _context.Books.AnyAsync(b => b.ISBN == book.ISBN);
        if (isbnExists)
            return Conflict("A book with this ISBN already exists."); // 409

        // Negative copies check
        if (book.AvailableCopies < 0)
            return BadRequest("Available copies cannot be negative.");

        _context.Books.Add(book);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetBook), new { id = book.BookId }, book); // 201
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateBook(int id, Book updated)
    {
        if (id != updated.BookId)
            return BadRequest("Book ID mismatch");

        var existing = await _context.Books.FindAsync(id);
        if (existing == null)
            return NotFound("Book not found");

        // Unique ISBN during update (ignore self)
        bool isbnExists = await _context.Books
            .AnyAsync(b => b.ISBN == updated.ISBN && b.BookId != id);

        if (isbnExists)
            return Conflict("Another book with this ISBN already exists.");

        if (updated.AvailableCopies < 0)
            return BadRequest("Available copies cannot be negative.");

        // Update fields
        existing.Title = updated.Title;
        existing.Author = updated.Author;
        existing.ISBN = updated.ISBN;
        existing.PublishedYear = updated.PublishedYear;
        existing.AvailableCopies = updated.AvailableCopies;

        await _context.SaveChangesAsync();

        return Ok(existing);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBook(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book == null)
            return NotFound("Book not found");

        _context.Books.Remove(book);
        await _context.SaveChangesAsync();

        return NoContent(); // 204
    }
}
