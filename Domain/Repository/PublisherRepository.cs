using LibraryWebAPI.Data;
using LibraryWebAPI.Model;
using LibraryWebAPI.Utils;
using Microsoft.EntityFrameworkCore;

namespace LibraryWebAPI.Domain.Repository;

[ScopedService]
public class PublisherRepository(AppDbContext context) : AbstractBaseRepository<Publisher, long>(context)
{
    public override async Task<List<Publisher>> GetAllAsync()
    {
        return await Context.Publishers.ToListAsync();
    }

    public override Task<Publisher?> GetByIdAsync(long id)
    {
        return Context.Publishers.Include(b => b.Books).FirstOrDefaultAsync(p => p.Id == id);
    }

    public override async Task<Publisher> CreateAsync(Publisher entity)
    {
        await Context.Publishers.AddAsync(entity);
        await Context.SaveChangesAsync();
        return entity;
    }

    public async Task<List<Publisher>> GetPublishersByIdsAsync(List<long> ids)
    {
        return await Context.Publishers.Where(x => ids.Contains(x.Id)).ToListAsync();
    }

    public override async Task<bool> UpdateAsync(long id, Publisher entity)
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

            if (!PublisherExists(id))
            {
                return false;
            }
            throw;
        }

        return true;
    }

    public override async Task<bool> DeleteAsync(long id)
    {
        var publisher = await GetByIdAsync(id);

        if (publisher == null)
        {
            return false;
        }

        Context.Publishers.Remove(publisher);
        await Context.SaveChangesAsync();
        return true;
    }
    private bool PublisherExists(long id)
    {
        return Context.Publishers.Any(u => u.Id == id);
    }
}