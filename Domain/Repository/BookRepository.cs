using LibraryWebAPI.Data;
using LibraryWebAPI.Model;
using LibraryWebAPI.Utils;
using Microsoft.EntityFrameworkCore;

namespace LibraryWebAPI.Domain.Repository;

[ScopedService]
public class BookRepository(AppDbContext context) : AbstractBaseRepository<Book, long>(context)
{
    public override async Task<List<Book>> GetAllAsync()
    {
       return await Context.Books.ToListAsync();
    }

    public override async Task<Book?> GetByIdAsync(long id)
    {
       return await Context.Books
           .Include(i => i.Images)
           .Include(g => g.Genres)
           .Include(g => g.Authors)
           .Include(g => g.Publishers)
           .FirstOrDefaultAsync(s => s.Id == id);
    }

    public override async Task<Book> CreateAsync(Book entity)
    {
        await Context.Books.AddAsync(entity);
        await Context.SaveChangesAsync();
        return entity;
    }
    

    public override async Task<bool> UpdateAsync(long id, Book entity)
    {
        if (id != entity.Id)
        {
            return false;
        }
        try
        {
            
            await Context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {

            if (!BookExists(id))
            {
                return false;
            }
            throw;
        }

        return true;
    }
    private bool BookExists(long id)
    {
        return Context.Books.Any(u => u.Id == id);
    }

    public override async Task<bool> DeleteAsync(long id)
    {
        var book = await GetByIdAsync(id);

        if (book == null)
        {
            return false;
        }

        Context.Books.Remove(book);
        await Context.SaveChangesAsync();
        return true;
    }
}