using LibraryWebAPI.Data;
using LibraryWebAPI.Model;
using LibraryWebAPI.Utils;

namespace LibraryWebAPI.Domain.Repository;

[ScopedService]
public class BookRepository(AppDbContext context) : AbstractBaseRepository<Book, long>(context)
{
    public override Task<List<Book>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public override Task<Book?> GetByIdAsync(long id)
    {
        throw new NotImplementedException();
    }

    public override async Task<Book> CreateAsync(Book entity)
    {
        await Context.Books.AddAsync(entity);
        await Context.SaveChangesAsync();
        return entity;
    }

    public override Task<bool> UpdateAsync(long id, Book entity)
    {
        throw new NotImplementedException();
    }

    public override Task<bool> DeleteAsync(long id)
    {
        throw new NotImplementedException();
    }
}