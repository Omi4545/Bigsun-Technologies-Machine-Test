using Microsoft.AspNetCore.Mvc;
using BooksWebApi.Data;
using Microsoft.EntityFrameworkCore;

namespace BooksWebApi.Controllers;

[ApiController]
[Route("api/reports")]
public class ReportsController : ControllerBase
{
    private readonly AppDbContext _db;
    public ReportsController(AppDbContext db) => _db = db;

    // GET /api/reports/top-borrowed
    [HttpGet("top-borrowed")]
    public async Task<IActionResult> TopBorrowed()
    {
        var top = await _db.BorrowRecords
            .GroupBy(b => b.BookId)
            .Select(g => new { BookId = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Take(5)
            .Join(_db.Books,
                  tb => tb.BookId,
                  b => b.BookId,
                  (tb, b) => new {
                      b.BookId,
                      b.Title,
                      b.Author,
                      tb.Count
                  })
            .ToListAsync();

        return Ok(top);
    }

    // GET /api/reports/overdue
    [HttpGet("overdue")]
    public async Task<IActionResult> Overdue()
    {
        var now = DateTime.UtcNow;
        var overdue = await _db.BorrowRecords
            .Where(br => !br.IsReturned && br.BorrowDate.AddDays(14) < now)
            .Include(br => br.Book)
            .Include(br => br.Member)
            .Select(br => new {
                br.BorrowId,
                br.BookId,
                BookTitle = br.Book!.Title,
                br.MemberId,
                MemberName = br.Member!.Name,
                br.BorrowDate,
                DueDate = br.BorrowDate.AddDays(14)
            })
            .OrderBy(x => x.DueDate)
            .ToListAsync();

        return Ok(overdue);
    }
}
