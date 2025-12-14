using Microsoft.EntityFrameworkCore;
using Task_2.Data;
using Task_2.Interfaces;
using Task_2.Models;

namespace Task_2.Repositories;

public class BookRepository : IBookRepository
{
    private readonly AppDbContext _context;

    public BookRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Book>> GetAll()
        => await _context.Books.ToListAsync();

    public async Task<Book?> GetById(int id)
        => await _context.Books.FirstOrDefaultAsync(b => b.Id == id);


    public async Task<Book> Add(Book book)
    {
        _context.Books.Add(book);
        await _context.SaveChangesAsync();
        return book;
    }

    public async Task<Book?> Update(Book book)
    {
        var existing = await _context.Books.FindAsync(book.Id);
        if (existing == null)
            return null;

        existing.Title = book.Title;
        existing.Year = book.Year;
        existing.Description = book.Description;
        existing.AuthorId = book.AuthorId;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> Delete(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book == null)
            return false;

        _context.Books.Remove(book);
        await _context.SaveChangesAsync();
        return true;
    }
}