using LibraryWebAPI.Data;
using LibraryWebAPI.Model;
using LibraryWebAPI.Utils;
using Microsoft.EntityFrameworkCore;

namespace LibraryWebAPI.Domain.Repository;

[ScopedService]
public class UserRepository(AppDbContext context) : AbstractBaseRepository<User, long>(context)
{
    public override async Task<List<User>> GetAllAsync()
    {
        return await Context.Users.ToListAsync();
    }

    public override async Task<User?> GetByIdAsync(long id)
    {
        return await Context.Users.FindAsync(id);
    }

    public async Task<User?> FindByPhoneNumberAsync(string phoneNumber)
    {
        return await Context.Users.FirstOrDefaultAsync(u => u.PhoneNumber == phoneNumber);
    }

    public override async Task<User> CreateAsync(User entity)
    {
        await Context.Users.AddAsync(entity);
        await Context.SaveChangesAsync();
        return entity;
    }

    public override Task<bool> UpdateAsync(long id, User entity)
    {
        throw new NotImplementedException();
    }

    public override Task<bool> DeleteAsync(long id)
    {
        throw new NotImplementedException();
    }
}