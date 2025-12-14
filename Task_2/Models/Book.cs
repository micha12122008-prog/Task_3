using Task_2.Models;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public int Year { get; set; }
    public string Description { get; set; } = null!;

    public int AuthorId { get; set; }
    public Author Author { get; set; } = null!;
}