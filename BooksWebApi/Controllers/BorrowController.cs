using Microsoft.AspNetCore.Mvc;
using BooksWebApi.Data;
using BooksWebApi.Models;
using BooksWebApi.Dtos;
using Microsoft.EntityFrameworkCore;

namespace BooksWebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BorrowController : ControllerBase
{
    private readonly AppDbContext _db;
    public BorrowController(AppDbContext db) => _db = db;

    // POST /api/borrow
    [HttpPost]
    public async Task<IActionResult> BorrowBook([FromBody] BorrowRequestDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        // validate member and book exist
        var member = await _db.Members.FindAsync(dto.MemberId);
        if (member == null) return NotFound($"Member {dto.MemberId} not found.");

        var book = await _db.Books.FindAsync(dto.BookId);
        if (book == null) return NotFound($"Book {dto.BookId} not found.");

        if (book.AvailableCopies <= 0)
            return BadRequest("No copies available to borrow.");

        // Use a transaction to avoid race conditions
        using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            // decrement copies
            book.AvailableCopies -= 1;
            _db.Books.Update(book);

            var record = new BorrowRecord
            {
                MemberId = dto.MemberId,
                BookId = dto.BookId,
                BorrowDate = DateTime.UtcNow,
                IsReturned = false
            };

            _db.BorrowRecords.Add(record);
            await _db.SaveChangesAsync();

            await tx.CommitAsync();

            // return created record with id
            return CreatedAtAction(nameof(GetBorrowById), new { id = record.BorrowId }, record);
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            return StatusCode(500, $"Internal error: {ex.Message}");
        }
    }

    // POST /api/borrow/return
    [HttpPost("return")]
    public async Task<IActionResult> ReturnBook([FromBody] ReturnRequestDto dto)
    {
        var record = await _db.BorrowRecords
            .Include(r => r.Book)
            .FirstOrDefaultAsync(r => r.BorrowId == dto.BorrowId);

        if (record == null) return NotFound("Borrow record not found.");
        if (record.IsReturned) return BadRequest("Book is already returned.");

        using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            record.IsReturned = true;
            record.ReturnDate = DateTime.UtcNow;
            _db.BorrowRecords.Update(record);

            // increment book copies
            if (record.Book != null)
            {
                record.Book.AvailableCopies += 1;
                _db.Books.Update(record.Book);
            }
            await _db.SaveChangesAsync();
            await tx.CommitAsync();

            return Ok(record);
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            return StatusCode(500, $"Internal error: {ex.Message}");
        }
    }

    // GET /api/borrow/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetBorrowById(int id)
    {
        var rec = await _db.BorrowRecords
            .Include(r => r.Book)
            .Include(r => r.Member)
            .FirstOrDefaultAsync(r => r.BorrowId == id);

        if (rec == null) return NotFound();
        return Ok(rec);
    }

    // GET /api/borrow/member/{memberId}
    [HttpGet("member/{memberId}")]
    public async Task<IActionResult> GetBorrowedByMember(int memberId)
    {
        var list = await _db.BorrowRecords
            .Where(r => r.MemberId == memberId && !r.IsReturned)
            .Include(r => r.Book)
            .Select(r => new {
                r.BorrowId,
                r.BookId,
                Title = r.Book != null ? r.Book.Title : null,
                r.BorrowDate,
                DueDate = r.BorrowDate.AddDays(14)
            })
            .ToListAsync();

        return Ok(list);
    }
    // GET /api/borrow/notreturned
    [HttpGet("notreturned")]
    // GET /api/borrow/unreturned
    [HttpGet("unreturned")]
    public async Task<IActionResult> GetAllUnreturned()
    {
        var list = await _db.BorrowRecords
            .Where(r => !r.IsReturned)
            .Include(r => r.Book)
            .Include(r => r.Member)
            .Select(r => new {
                r.BorrowId,
                r.BookId,
                Title = r.Book != null ? r.Book.Title : "",
                r.BorrowDate,
                DueDate = r.BorrowDate.AddDays(14)
            })
            .ToListAsync();

        return Ok(list);
    }


}
