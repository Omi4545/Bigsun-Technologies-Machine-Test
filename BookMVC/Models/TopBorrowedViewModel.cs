namespace BookMVC.Models;
public class TopBorrowedViewModel
{
    public int BookId { get; set; }
    public string? Title { get; set; }
    public string? Author { get; set; }
    public int Count { get; set; }
}
