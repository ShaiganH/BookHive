namespace BookHive.DTOs;

public class MemberResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public DateOnly MembershipDate { get; set; }
}