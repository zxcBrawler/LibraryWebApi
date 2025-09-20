using LibraryWebAPI.Data;
using LibraryWebAPI.Model;
using LibraryWebAPI.Utils;

namespace LibraryWebAPI.Domain.Repository;

[ScopedService]
public class AuthorBookRepository(AppDbContext context) : AbstractBaseRepository<AuthorBook, long>(context)
{
    public override Task<List<AuthorBook>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public override Task<AuthorBook?> GetByIdAsync(long id)
    {
        throw new NotImplementedException();
    }

    public override Task<AuthorBook> CreateAsync(AuthorBook entity)
    {
        throw new NotImplementedException();
    }

    public override Task<bool> UpdateAsync(long id, AuthorBook entity)
    {
        throw new NotImplementedException();
    }

    public override Task<bool> DeleteAsync(long id)
    {
        throw new NotImplementedException();
    }
}