using System.ComponentModel.DataAnnotations;

namespace BookHive.Models;

public class Member
{
    [Key]
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public DateOnly MembershipDate { get; set; }
    public List<Loan> Loans { get; set; } = new List<Loan>();
}