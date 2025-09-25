using LibraryWebAPI.Data;
using LibraryWebAPI.Domain.Repository;
using LibraryWebAPI.Model.Enum;
using Microsoft.EntityFrameworkCore;

namespace LibraryWebAPI.Utils;

public class BookLoanStatusCheckService(AppDbContext context,
    BookLoanStatusRepository repository) : IBookLoanStatusCheckService
{
    public async Task CheckStatuses()
    {
        var overdueStatus = await repository.GetStatusByName(BookLoanStatusEnum.Overdue.ToString());
        var lostStatus = await repository.GetStatusByName(BookLoanStatusEnum.Lost.ToString());
        
        var overdue = await context.BookLoans
            .Where(s => s.DueDate < DateOnly.FromDateTime(DateTime.Today) && s.CurrentStatus != overdueStatus && s.CurrentStatus != lostStatus && s.ReturnDate == null).ToListAsync();

        foreach (var overdueBookLoan in overdue)
        {
            overdueBookLoan.CurrentStatus = overdueStatus!;
            overdueBookLoan.LastUpdated = DateTime.UtcNow;
            context.BookLoans.Update(overdueBookLoan);
            await context.SaveChangesAsync();
        }
    }
}