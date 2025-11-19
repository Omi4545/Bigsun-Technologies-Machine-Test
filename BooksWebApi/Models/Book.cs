using System.ComponentModel.DataAnnotations;

namespace BooksWebApi.Models;

public class Book
{
    public int BookId { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Author { get; set; } = string.Empty;

    [Required]
    [RegularExpression(@"^\d{10}(\d{3})?$", ErrorMessage = "ISBN must be 10 or 13 digits.")]
    public string ISBN { get; set; } = string.Empty;

    [Range(1, 2100)]
    public int PublishedYear { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Copies cannot be negative.")]
    public int AvailableCopies { get; set; }
}
