using Task_2.Models;

namespace Task_2.Interfaces;

public interface IAuthorRepository
{
    Task<IEnumerable<Author>> GetAll();
    Task<Author?> GetById(int id);
    Task<Author> Add(Author author);
    Task<Author?> Update(Author author);
    Task<bool> Delete(int id);
}