using LibraryWebAPI.Data;
using LibraryWebAPI.Utils;

namespace LibraryWebAPI.Domain.Repository;

[ScopedService]
public class BookGenreRepository(AppDbContext context) : AbstractBaseRepository<BookGenreRepository, long>(context)
{
    public override Task<List<BookGenreRepository>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public override Task<BookGenreRepository?> GetByIdAsync(long id)
    {
        throw new NotImplementedException();
    }

    public override Task<BookGenreRepository> CreateAsync(BookGenreRepository entity)
    {
        throw new NotImplementedException();
    }

    public override Task<bool> UpdateAsync(long id, BookGenreRepository entity)
    {
        throw new NotImplementedException();
    }

    public override Task<bool> DeleteAsync(long id)
    {
        throw new NotImplementedException();
    }
}