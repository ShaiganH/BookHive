using System.ComponentModel.DataAnnotations;

namespace BookHive.Models;
public class Book
{
    [Key]
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string Author { get; set; } = null!;
    public string ISBN { get; set; } = null!;
    public DateOnly? PublishedDate { get; set; }
    public bool IsAvailable { get; set; } = true;
    public List<Loan> Loans { get; set; } = new List<Loan>();
}