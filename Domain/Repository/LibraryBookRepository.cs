using LibraryWebAPI.Data;
using LibraryWebAPI.Model;
using LibraryWebAPI.Utils;

namespace LibraryWebAPI.Domain.Repository;

[ScopedService]
public class LibraryBookRepository(AppDbContext context) : AbstractBaseRepository<LibraryBook, long>(context)
{
    public override Task<List<LibraryBook>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public override Task<LibraryBook?> GetByIdAsync(long id)
    {
        throw new NotImplementedException();
    }

    public override Task<LibraryBook> CreateAsync(LibraryBook entity)
    {
        throw new NotImplementedException();
    }

    public override Task<bool> UpdateAsync(long id, LibraryBook entity)
    {
        throw new NotImplementedException();
    }

    public override Task<bool> DeleteAsync(long id)
    {
        throw new NotImplementedException();
    }
}