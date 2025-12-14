using Task_2.Interfaces;
using Task_2.Models;

namespace Task_2.Repositories.InMemory;

public class AuthorRepositoryInMemory : IAuthorRepository
{
    private readonly List<Author> _authors = new();

    public Task<IEnumerable<Author>> GetAll()
        => Task.FromResult(_authors.AsEnumerable());

    public Task<Author?> GetById(int id)
        => Task.FromResult(_authors.FirstOrDefault(a => a.Id == id));

    public Task<Author> Add(Author author)
    {
        author.Id = _authors.Count + 1;
        _authors.Add(author);
        return Task.FromResult(author);
    }

    public Task<Author?> Update(Author author)
    {
        var existing = _authors.FirstOrDefault(a => a.Id == author.Id);
        if (existing == null) return Task.FromResult<Author?>(null);

        existing.Name = author.Name;
        return Task.FromResult(existing);
    }

    public Task<bool> Delete(int id)
    {
        var author = _authors.FirstOrDefault(a => a.Id == id);
        if (author == null) return Task.FromResult(false);

        _authors.Remove(author);
        return Task.FromResult(true);
    }
}