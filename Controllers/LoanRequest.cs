namespace BookHive.Controllers;

public class LoanRequest
{
    public int BookId { get; set; }
    public int MemberId { get; set; } 
    public DateOnly dueDate {get; set;}
}