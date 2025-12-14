using Task_2.Interfaces;
using Task_2.Models;

namespace Task_2.Services;

public class AuthorService : IAuthorService
{
    private readonly IAuthorRepository _repo;
    private readonly IBookRepository _bookRepo;

    public AuthorService(IAuthorRepository repo, IBookRepository bookRepo)
    {
        _repo = repo;
        _bookRepo = bookRepo;
    }

    public Task<IEnumerable<Author>> GetAll() => _repo.GetAll();

    public async Task<(Author? Author, IEnumerable<Book> Books)> GetById(int id)
    {
        var author = await _repo.GetById(id);
        if (author == null)
            return (null, Enumerable.Empty<Book>());

        var books = await _bookRepo.GetAll();
        var authorBooks = books.Where(b => b.AuthorId == id);

        return (author, authorBooks);
    }

    public async Task<(bool Success, string Error, Author? Author)> Add(Author author)
    {
        if (string.IsNullOrWhiteSpace(author.Name))
            return (false, "Ім'я автора не може бути пустим", null);

        var created = await _repo.Add(author);
        return (true, "", created);
    }

    public async Task<(bool Success, string Error, Author? Author)> Update(Author author)
    {
        var updated = await _repo.Update(author);

        if (updated == null)
            return (false, "Автор не знайдений", null);

        return (true, "", updated);
    }

    public Task<bool> Delete(int id) => _repo.Delete(id);
}