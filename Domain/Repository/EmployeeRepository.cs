using LibraryWebAPI.Data;
using LibraryWebAPI.Model;
using LibraryWebAPI.Utils;
using Microsoft.EntityFrameworkCore;

namespace LibraryWebAPI.Domain.Repository;

[ScopedService]
public class EmployeeRepository(AppDbContext context) : AbstractBaseRepository<Employee, long>(context)
{
    
    public async Task<Employee?> GetEmployeeByNumber(string number)
    {
        return await Context.Employees.Include(u => u.User).Include(e => e.User.Role).FirstOrDefaultAsync(e => e.EmployeeNumber == number);
    }
    
    public override async Task<List<Employee>> GetAllAsync()
    {
        return await Context.Employees.Include(u => u.User).Include(e => e.User.Role).ToListAsync();
    }

    public override async Task<Employee?> GetByIdAsync(long id)
    {
        return await Context.Employees.Include(u => u.User).Include(e => e.User.Role).Include(l => l.Library).FirstOrDefaultAsync(u => u.UserId == id);
    }

    public override async Task<Employee> CreateAsync(Employee entity)
    {
        await Context.Employees.AddAsync(entity);
        await Context.SaveChangesAsync();
        return entity;
    }

    public override async Task<bool> UpdateAsync(long id, Employee entity)
    {
        if (id != entity.User.Id)
        {
            return false;
        }
        try
        {
            await Context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {

            if (!EmployeeExists(id))
            {
                return false;
            }
            throw;
        }

        return true;
    }
    private bool EmployeeExists(long id)
    {
        return Context.Employees.Any(u => u.User.Id == id);
    }
    public override async Task<bool> DeleteAsync(long id)
    {
        var employee = await GetByIdAsync(id);

        if (employee == null)
        {
            return false;
        }

        Context.Employees.Remove(employee);
        await Context.SaveChangesAsync();
        return true;
    }
}