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

    public override Task<Library> CreateAsync(Library entity)
    {
        throw new NotImplementedException();
    }

    public override Task<bool> UpdateAsync(long id, Library entity)
    {
        throw new NotImplementedException();
    }

    public override Task<bool> DeleteAsync(long id)
    {
        throw new NotImplementedException();
    }
}