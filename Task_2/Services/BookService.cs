using Task_2.Interfaces;
using Task_2.Models;

namespace Task_2.Services;

public class BookService : IBookService
{
    private readonly IBookRepository _repo;
    private readonly IAuthorRepository _authorRepo;
    private readonly IDescriptionValidatorService _validator;

    public BookService(
        IBookRepository repo,
        IAuthorRepository authorRepo,
        IDescriptionValidatorService validator)
    {
        _repo = repo;
        _authorRepo = authorRepo;
        _validator = validator;
    }

    public Task<IEnumerable<Book>> GetAll()
        => _repo.GetAll();

    public Task<Book?> GetById(int id)
        => _repo.GetById(id);

    public async Task<(bool Success, string Error, Book? Result)> Add(Book book)
    {
        if (await _authorRepo.GetById(book.AuthorId) == null)
            return (false, "Автор з таким ID не існує", null);

        if (_validator.HasProhibitedWords(book.Description))
            return (false, "Опис містить заборонені слова!", null);

        var created = await _repo.Add(book);
        return (true, "", created);
    }

    public async Task<(bool Success, string Error, Book? Result)> Update(Book book)
    {
        if (await _authorRepo.GetById(book.AuthorId) == null)
            return (false, "Автор з таким ID не існує", null);

        if (_validator.HasProhibitedWords(book.Description))
            return (false, "Опис містить заборонені слова!", null);

        var updated = await _repo.Update(book);

        if (updated == null)
            return (false, "Книгу не знайдено", null);

        return (true, "", updated);
    }

    public Task<bool> Delete(int id)
        => _repo.Delete(id);
}