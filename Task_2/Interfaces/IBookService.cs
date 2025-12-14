using Task_2.Models;

namespace Task_2.Interfaces;

public interface IBookService
{
    Task<IEnumerable<Book>> GetAll();
    Task<Book?> GetById(int id);
    Task<(bool Success, string Error, Book? Result)> Add(Book book);
    Task<(bool Success, string Error, Book? Result)> Update(Book book);
    Task<bool> Delete(int id);
}