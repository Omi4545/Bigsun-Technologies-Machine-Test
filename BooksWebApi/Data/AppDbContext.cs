using Microsoft.EntityFrameworkCore;
using BooksWebApi.Models;

namespace BooksWebApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Book> Books { get; set; }
    public DbSet<Member> Members { get; set; }
    // AppDbContext.cs
    public DbSet<BorrowRecord> BorrowRecords { get; set; } = null!;

}
