using LibraryWebAPI.Data;
using LibraryWebAPI.Model;
using LibraryWebAPI.Utils;
using Microsoft.EntityFrameworkCore;

namespace LibraryWebAPI.Domain.Repository;

[ScopedService]
public class ImageRepository(AppDbContext context) : AbstractBaseRepository<Image, long>(context)
{
    public override async Task<List<Image>> GetAllAsync()
    {
        return await Context.Images.ToListAsync();
    }

    public override async Task<Image?> GetByIdAsync(long id)
    {
        return await Context.Images.FindAsync(id);
    }
    public  async Task<List<Image>> GetAllByBookIdAsync(long id)
    {
        return await Context.Images.Where(bi => bi.BookId == id).ToListAsync();
    }
    public override async Task<Image> CreateAsync(Image entity)
    {
        await Context.Images.AddAsync(entity);
        await Context.SaveChangesAsync();
        return entity;
    }

    public override async Task<bool> UpdateAsync(long id, Image entity)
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

            if (!ImageExists(id))
            {
                return false;
            }
            throw;
        }

        return true;
    }
    private bool ImageExists(long id)
    {
        return Context.Images.Any(u => u.Id == id);
    }

    public override async Task<bool> DeleteAsync(long id)
    {
        var image = await GetByIdAsync(id);

        if (image == null)
        {
            return false;
        }

        Context.Images.Remove(image);
        await Context.SaveChangesAsync();
        return true;
    }
}