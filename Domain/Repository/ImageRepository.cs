using LibraryWebAPI.Data;
using LibraryWebAPI.Model;
using LibraryWebAPI.Utils;

namespace LibraryWebAPI.Domain.Repository;

[ScopedService]
public class ImageRepository(AppDbContext context) : AbstractBaseRepository<Image, long>(context)
{
    public override Task<List<Image>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public override Task<Image?> GetByIdAsync(long id)
    {
        throw new NotImplementedException();
    }

    public override Task<Image> CreateAsync(Image entity)
    {
        throw new NotImplementedException();
    }

    public override Task<bool> UpdateAsync(long id, Image entity)
    {
        throw new NotImplementedException();
    }

    public override Task<bool> DeleteAsync(long id)
    {
        throw new NotImplementedException();
    }
}