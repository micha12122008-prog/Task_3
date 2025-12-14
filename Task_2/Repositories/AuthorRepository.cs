using Microsoft.EntityFrameworkCore;
using Task_2.Data;
using Task_2.Interfaces;
using Task_2.Models;

namespace Task_2.Repositories;

public class AuthorRepository : IAuthorRepository
{
    private readonly AppDbContext _context;

    public AuthorRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Author>> GetAll()
        => await _context.Authors.ToListAsync();

    public async Task<Author?> GetById(int id)
        => await _context.Authors
            .FirstOrDefaultAsync(a => a.Id == id);

    public async Task<Author> Add(Author author)
    {
        _context.Authors.Add(author);
        await _context.SaveChangesAsync();
        return author;
    }

    public async Task<Author?> Update(Author author)
    {
        var existing = await _context.Authors.FindAsync(author.Id);
        if (existing == null)
            return null;

        existing.Name = author.Name;
        await _context.SaveChangesAsync();

        return existing;
    }

    public async Task<bool> Delete(int id)
    {
        var author = await _context.Authors.FindAsync(id);
        if (author == null)
            return false;

        _context.Authors.Remove(author);
        await _context.SaveChangesAsync();
        return true;
    }
}