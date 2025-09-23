using LibraryWebAPI.Data;
using LibraryWebAPI.Model;
using LibraryWebAPI.Model.Enum;
using LibraryWebAPI.Utils;
using Microsoft.EntityFrameworkCore;

namespace LibraryWebAPI.Domain.Repository;

[ScopedService]
public class BookLoanStatusRepository(AppDbContext context) : AbstractBaseRepository<BookLoanStatus, long>(context)
{
    public override Task<List<BookLoanStatus>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public override async Task<BookLoanStatus?> GetByIdAsync(long id)
    {
        return await Context.BookLoanStatus.FindAsync(id);
    }

    public async Task<BookLoanStatus?> GetStatusByName(string statusValue)
    {
        return await Context.BookLoanStatus.FirstOrDefaultAsync(x => x.StatusName == statusValue);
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