using LibraryWebAPI.Data;
using LibraryWebAPI.Model;
using LibraryWebAPI.Utils;

namespace LibraryWebAPI.Domain.Repository;

[ScopedService]
public class BookLoanStatusRepository(AppDbContext context) : AbstractBaseRepository<BookLoanStatus, long>(context)
{
    public override Task<List<BookLoanStatus>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public override Task<BookLoanStatus?> GetByIdAsync(long id)
    {
        throw new NotImplementedException();
    }

    public override Task<BookLoanStatus> CreateAsync(BookLoanStatus entity)
    {
        throw new NotImplementedException();
    }

    public override Task<bool> UpdateAsync(long id, BookLoanStatus entity)
    {
        throw new NotImplementedException();
    }

    public override Task<bool> DeleteAsync(long id)
    {
        throw new NotImplementedException();
    }
}