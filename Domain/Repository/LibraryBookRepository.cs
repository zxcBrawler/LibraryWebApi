using LibraryWebAPI.Data;
using LibraryWebAPI.Data.Dto.Simple;
using LibraryWebAPI.Model;
using LibraryWebAPI.Utils;
using Microsoft.EntityFrameworkCore;

namespace LibraryWebAPI.Domain.Repository;

[ScopedService]
public class LibraryBookRepository(AppDbContext context) : AbstractBaseRepository<LibraryBook, long>(context)
{
    public override Task<List<LibraryBook>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public override async Task<LibraryBook?> GetByIdAsync(long id)
    {
        return await Context.LibraryBooks.Include(b => b.Book).Include(l => l.Library).Where(b => b.Id == id).FirstOrDefaultAsync();
    }

    public async Task<List<LibraryBook>> GetBooksFromLibrary()
    {
        return await Context.LibraryBooks.Include(b => b.Book).Include(l => l.Library)
            .ToListAsync();
    }

    public override Task<LibraryBook> CreateAsync(LibraryBook entity)
    {
        throw new NotImplementedException();
    }

    public override async Task<bool> UpdateAsync(long id, LibraryBook entity)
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

            if (!LibraryBookExists(id))
            {
                return false;
            }
            throw;
        }

        return true;
    }
    private bool LibraryBookExists(long id)
    {
        return Context.LibraryBooks.Any(u => u.Id == id);
    }

    public override Task<bool> DeleteAsync(long id)
    {
        throw new NotImplementedException();
    }
}