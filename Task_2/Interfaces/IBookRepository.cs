using Task_2.Models;

public interface IBookRepository
{
    Task<IEnumerable<Book>> GetAll();
    Task<Book?> GetById(int id);
    Task<Book> Add(Book book);
    Task<Book?> Update(Book book);
    Task<bool> Delete(int id);
}