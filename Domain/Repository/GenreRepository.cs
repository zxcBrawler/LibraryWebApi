using LibraryWebAPI.Data;
using LibraryWebAPI.Model;
using LibraryWebAPI.Utils;
using Microsoft.EntityFrameworkCore;

namespace LibraryWebAPI.Domain.Repository;

[ScopedService]
public class GenreRepository(AppDbContext context) : AbstractBaseRepository<Genre, long>(context)
{
    public override Task<List<Genre>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public override Task<Genre?> GetByIdAsync(long id)
    {
        throw new NotImplementedException();
    }

    public async Task<List<Genre>> GetGenresByIdsAsync(List<long> ids)
    {
        return await Context.Genres.Where(x => ids.Contains(x.Id)).ToListAsync();
    }

    public override Task<Genre> CreateAsync(Genre entity)
    {
        throw new NotImplementedException();
    }

    public override Task<bool> UpdateAsync(long id, Genre entity)
    {
        throw new NotImplementedException();
    }

    public override Task<bool> DeleteAsync(long id)
    {
        throw new NotImplementedException();
    }
}