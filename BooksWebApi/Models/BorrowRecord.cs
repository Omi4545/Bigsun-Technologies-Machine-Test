using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BooksWebApi.Models;

public class BorrowRecord
{
    [Key]
    public int BorrowId { get; set; }

    [Required]
    public int MemberId { get; set; }
    public Member? Member { get; set; }    // navigation (optional eager load)

    [Required]
    public int BookId { get; set; }
    public Book? Book { get; set; }        // navigation

    public DateTime BorrowDate { get; set; } = DateTime.UtcNow;
    public DateTime? ReturnDate { get; set; }
    public bool IsReturned { get; set; } = false;
}
