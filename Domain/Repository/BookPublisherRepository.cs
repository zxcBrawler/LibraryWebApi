using LibraryWebAPI.Data;
using LibraryWebAPI.Model;
using LibraryWebAPI.Utils;

namespace LibraryWebAPI.Domain.Repository;

[ScopedService]
public class BookPublisherRepository(AppDbContext context) : AbstractBaseRepository<BookPublisher, long>(context)
{
    public override Task<List<BookPublisher>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public override Task<BookPublisher?> GetByIdAsync(long id)
    {
        throw new NotImplementedException();
    }

    public override Task<BookPublisher> CreateAsync(BookPublisher entity)
    {
        throw new NotImplementedException();
    }

    public override Task<bool> UpdateAsync(long id, BookPublisher entity)
    {
        throw new NotImplementedException();
    }

    public override Task<bool> DeleteAsync(long id)
    {
        throw new NotImplementedException();
    }
}