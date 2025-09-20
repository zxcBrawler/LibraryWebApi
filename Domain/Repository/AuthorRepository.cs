using LibraryWebAPI.Data;
using LibraryWebAPI.Model;
using LibraryWebAPI.Utils;
using Microsoft.EntityFrameworkCore;

namespace LibraryWebAPI.Domain.Repository;
[ScopedService]
public class AuthorRepository(AppDbContext context) : AbstractBaseRepository<Author, long>(context)
{
    public override Task<List<Author>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public override Task<Author?> GetByIdAsync(long id)
    {
        throw new NotImplementedException();
    }

    public async Task<List<Author>> GetAuthorsByIdsAsync(List<long> ids)
    {
        return await Context.Authors.Where(x => ids.Contains(x.Id)).ToListAsync();
    }

    public override Task<Author> CreateAsync(Author entity)
    {
        throw new NotImplementedException();
    }

    public override Task<bool> UpdateAsync(long id, Author entity)
    {
        throw new NotImplementedException();
    }

    public override Task<bool> DeleteAsync(long id)
    {
        throw new NotImplementedException();
    }
}