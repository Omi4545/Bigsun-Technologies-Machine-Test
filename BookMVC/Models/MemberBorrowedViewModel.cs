namespace BookMVC.Models
{
    public class MemberBorrowedViewModel
    {
        public int BorrowId { get; set; }
        public int BookId { get; set; }
        public string Title { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
    }
}
