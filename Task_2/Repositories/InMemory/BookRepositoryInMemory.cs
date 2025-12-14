using Task_2.Interfaces;
using Task_2.Models;

namespace Task_2.Repositories.InMemory;

public class BookRepositoryInMemory : IBookRepository
{
    private readonly List<Book> _books = new();

    public Task<IEnumerable<Book>> GetAll()
        => Task.FromResult(_books.AsEnumerable());

    public Task<Book?> GetById(int id)
        => Task.FromResult(_books.FirstOrDefault(b => b.Id == id));

    public Task<Book> Add(Book book)
    {
        book.Id = _books.Count + 1;
        _books.Add(book);
        return Task.FromResult(book);
    }

    public Task<Book?> Update(Book book)
    {
        var existing = _books.FirstOrDefault(b => b.Id == book.Id);
        if (existing == null)
            return Task.FromResult<Book?>(null);

        existing.Title = book.Title;
        existing.Year = book.Year;
        existing.Description = book.Description;
        existing.AuthorId = book.AuthorId;

        return Task.FromResult<Book?>(existing);
    }

    public Task<bool> Delete(int id)
    {
        var book = _books.FirstOrDefault(b => b.Id == id);
        if (book == null)
            return Task.FromResult(false);

        _books.Remove(book);
        return Task.FromResult(true);
    }
}