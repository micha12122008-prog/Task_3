using Task_2.Models;

namespace Task_2.Interfaces;

public interface IAuthorService
{
    Task<IEnumerable<Author>> GetAll();
    Task<(Author? Author, IEnumerable<Book> Books)> GetById(int id);
    Task<(bool Success, string Error, Author? Author)> Add(Author author);
    Task<(bool Success, string Error, Author? Author)> Update(Author author);
    Task<bool> Delete(int id);
}