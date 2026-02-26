public class BookResponse
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string Author { get; set; } = null!;
    public string ISBN { get; set; } = null!;
    public DateOnly? PublishedDate { get; set; }
    public bool IsAvailable { get; set; }
}