using LibraryWebAPI.Data;
using LibraryWebAPI.Model;
using LibraryWebAPI.Utils;
using Microsoft.EntityFrameworkCore;

namespace LibraryWebAPI.Domain.Repository;

[ScopedService]
public class GenreRepository(AppDbContext context) : AbstractBaseRepository<Genre, long>(context)
{
    public override async Task<List<Genre>> GetAllAsync()
    {
        return await Context.Genres.ToListAsync();
    }

    public override async Task<Genre?> GetByIdAsync(long id)
    {
        return await Context.Genres.FindAsync(id);
    }

    public async Task<List<Genre>> GetGenresByIdsAsync(List<long> ids)
    {
        return await Context.Genres.Where(x => ids.Contains(x.Id)).ToListAsync();
    }

    public override async Task<Genre> CreateAsync(Genre entity)
    {
        await Context.Genres.AddAsync(entity);
        await Context.SaveChangesAsync();
        return entity;
    }

    public override async Task<bool> UpdateAsync(long id, Genre entity)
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

            if (!GenreExists(id))
            {
                return false;
            }
            throw;
        }

        return true;
    }
    private bool GenreExists(long id)
    {
        return Context.Genres.Any(u => u.Id == id);
    }

    public override async Task<bool> DeleteAsync(long id)
    {
        var genre = await GetByIdAsync(id);

        if (genre == null)
        {
            return false;
        }

        Context.Genres.Remove(genre);
        await Context.SaveChangesAsync();
        return true;
    }
}