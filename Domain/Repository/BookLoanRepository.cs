using LibraryWebAPI.Data;
using LibraryWebAPI.Model;
using LibraryWebAPI.Utils;

namespace LibraryWebAPI.Domain.Repository;

[ScopedService]
public class BookLoanRepository(AppDbContext context) : AbstractBaseRepository<BookLoan, long> (context)
{
    public override Task<List<BookLoan>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public override Task<BookLoan?> GetByIdAsync(long id)
    {
        throw new NotImplementedException();
    }

    public override Task<BookLoan> CreateAsync(BookLoan entity)
    {
        throw new NotImplementedException();
    }

    public override Task<bool> UpdateAsync(long id, BookLoan entity)
    {
        throw new NotImplementedException();
    }

    public override Task<bool> DeleteAsync(long id)
    {
        throw new NotImplementedException();
    }
}