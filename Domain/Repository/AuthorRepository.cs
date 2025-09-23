using LibraryWebAPI.Data;
using LibraryWebAPI.Model;
using LibraryWebAPI.Utils;
using Microsoft.EntityFrameworkCore;

namespace LibraryWebAPI.Domain.Repository;
[ScopedService]
public class AuthorRepository(AppDbContext context) : AbstractBaseRepository<Author, long>(context)
{
    public override async Task<List<Author>> GetAllAsync()
    {
        return await Context.Authors.ToListAsync();
    }

    public override async Task<Author?> GetByIdAsync(long id)
    {
        return await Context.Authors.FindAsync(id);
    }

    public async Task<List<Author>> GetAuthorsByIdsAsync(List<long> ids)
    {
        return await Context.Authors.Where(x => ids.Contains(x.Id)).ToListAsync();
    }

    public override async Task<Author> CreateAsync(Author entity)
    {
        await Context.Authors.AddAsync(entity);
        await Context.SaveChangesAsync();
        return entity;
    }

    public override async Task<bool> UpdateAsync(long id, Author entity)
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

            if (!AuthorExists(id))
            {
                return false;
            }
            throw;
        }

        return true;
    }
    private bool AuthorExists(long id)
    {
        return Context.Authors.Any(u => u.Id == id);
    }

    public override async Task<bool> DeleteAsync(long id)
    {
        var author = await GetByIdAsync(id);

        if (author == null)
        {
            return false;
        }

        Context.Authors.Remove(author);
        await Context.SaveChangesAsync();
        return true;
    }
}