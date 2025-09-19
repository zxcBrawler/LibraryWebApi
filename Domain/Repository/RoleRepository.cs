using LibraryWebAPI.Data;
using LibraryWebAPI.Model;
using LibraryWebAPI.Utils;
using Microsoft.EntityFrameworkCore;

namespace LibraryWebAPI.Domain.Repository;

[ScopedService]
public class RoleRepository(AppDbContext context) : AbstractBaseRepository<Role, long>(context)
{
    public override async Task<List<Role>> GetAllAsync()
    {
        return await Context.Roles.ToListAsync();
    }

    public override async Task<Role?> GetByIdAsync(long id)
    {
        return await Context.Roles.FindAsync(id);
    }

    public override Task<Role> CreateAsync(Role entity)
    {
        throw new NotImplementedException();
    }

    public override Task<bool> UpdateAsync(long id, Role entity)
    {
        throw new NotImplementedException();
    }

    public override Task<bool> DeleteAsync(long id)
    {
        throw new NotImplementedException();
    }
}