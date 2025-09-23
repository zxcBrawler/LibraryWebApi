using LibraryWebAPI.Data;
using LibraryWebAPI.Model;
using LibraryWebAPI.Utils;
using Microsoft.EntityFrameworkCore;

namespace LibraryWebAPI.Domain.Repository;

[ScopedService]
public class LibraryRepository(AppDbContext context) : AbstractBaseRepository<Library, long>(context)
{
    public override async Task<List<Library>> GetAllAsync()
    {
        return await Context.Libraries.ToListAsync();
    }

    public override async Task<Library?> GetByIdAsync(long id)
    {
        return await Context.Libraries.FindAsync(id);
    }

    public override async Task<Library> CreateAsync(Library entity)
    {
        await Context.Libraries.AddAsync(entity);
        await Context.SaveChangesAsync();
        return entity;
    }

    public override async Task<bool> UpdateAsync(long id, Library entity)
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

            if (!LibraryExists(id))
            {
                return false;
            }
            throw;
        }

        return true;
    }
    private bool LibraryExists(long id)
    {
        return Context.Libraries.Any(u => u.Id == id);
    }

    public override async Task<bool> DeleteAsync(long id)
    {
        var library = await GetByIdAsync(id);

        if (library == null)
        {
            return false;
        }

        Context.Libraries.Remove(library);
        await Context.SaveChangesAsync();
        return true;
    }
}