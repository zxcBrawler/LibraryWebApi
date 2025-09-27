using LibraryWebAPI.Data;
using LibraryWebAPI.Model;
using LibraryWebAPI.Utils;
using Microsoft.EntityFrameworkCore;

namespace LibraryWebAPI.Domain.Repository;

[ScopedService]
public class BookLoanRepository(AppDbContext context) : AbstractBaseRepository<BookLoan, long> (context)
{
    public override async Task<List<BookLoan>> GetAllAsync()
    {
        return await Context.BookLoans
            .Include(s => s.CurrentStatus)
            .Include(u => u.User)
            .Include(b => b.LibraryBook)
            .Include(lb => lb.LibraryBook.Book)
            .Include(lb => lb.LibraryBook.Library)
            .ToListAsync();
    }

    public override async Task<BookLoan?> GetByIdAsync(long id)
    {
        return await Context.BookLoans.FindAsync(id);
    }

    public override async Task<BookLoan> CreateAsync(BookLoan entity)
    {
        await Context.BookLoans.AddAsync(entity);
        await Context.SaveChangesAsync();
        return entity;
    }

    public override async Task<bool> UpdateAsync(long id, BookLoan entity)
    {
        if (id != entity.Id)
        {
            return false;
        }
        try
        {
            await Context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {

            if (!BookLoanExists(id))
            {
                return false;
            }
            throw;
        }

        return true;
    }
    private bool BookLoanExists(long id)
    {
        return Context.BookLoans.Any(u => u.Id == id);
    }

    public override Task<bool> DeleteAsync(long id)
    {
        throw new NotImplementedException();
    }
}