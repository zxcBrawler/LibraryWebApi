using LibraryWebAPI.Data;
using LibraryWebAPI.Data.Dto.Complex;
using LibraryWebAPI.Data.Dto.Simple;
using LibraryWebAPI.Model;

namespace LibraryWebAPI.Domain.Service;

public interface IImageService
{
    Task<DataState<ImageSimpleDto>> UploadImage(IFormFile? file, long bookId);
    Task<DataState<List<ImageSimpleDto>>> GetBookImages(long bookId);
    Task<Image?> GetImage(long id);
    Task<bool> DeleteImage(long imageId);
}