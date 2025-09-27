using AutoMapper;
using LibraryWebAPI.Data;
using LibraryWebAPI.Data.Dto.Simple;
using LibraryWebAPI.Domain.Repository;
using LibraryWebAPI.Model;

namespace LibraryWebAPI.Domain.Service.Impl;

public class ImageServiceImpl(ImageRepository imageRepository, BookRepository bookRepository, IMapper mapper) : IImageService
{
    public async Task<DataState<ImageSimpleDto>> UploadImage(IFormFile? file, long bookId)
    {
        try
        {
            if (file == null || file.Length == 0)
                return DataState<ImageSimpleDto>.Failure("File is not selected", StatusCodes.Status400BadRequest);
            
            var book = await bookRepository.GetByIdAsync(bookId);
            if (book == null)
                return DataState<ImageSimpleDto>.Failure("Book not found", StatusCodes.Status400BadRequest);
            
            if (file.Length > 5 * 1024 * 1024)
                return DataState<ImageSimpleDto>.Failure("File is too big", StatusCodes.Status400BadRequest);

            
            var allowedMimeTypes = new[] { "image/jpeg", "image/png", "image/gif" };
            if (!allowedMimeTypes.Contains(file.ContentType))
                return DataState<ImageSimpleDto>.Failure("Unsupported format", StatusCodes.Status400BadRequest);

            using var memoryStream = new MemoryStream();
            await file.CopyToAsync(memoryStream);

            var image = new Image
            {
                FileName = Path.GetFileName(file.FileName),
                ImageData = memoryStream.ToArray(),
                MimeType = file.ContentType,
                FileSize = file.Length,
                BookId = bookId,
                Book = book
            };
            await imageRepository.CreateAsync(image);
            return DataState<ImageSimpleDto>.Success(mapper.Map<ImageSimpleDto>(image), StatusCodes.Status200OK);
        }
        catch (Exception e)
        {
            return DataState<ImageSimpleDto>.Failure(e.Message, StatusCodes.Status500InternalServerError);
        }
    }

    public async Task<DataState<List<ImageSimpleDto>>> GetBookImages(long bookId)
    {
        try
        {
            var images = await imageRepository.GetAllByBookIdAsync(bookId);
            return DataState<List<ImageSimpleDto>>.Success(mapper.Map<List<ImageSimpleDto>>(images), StatusCodes.Status200OK);  
        }
        catch (Exception e)
        {
            return DataState<List<ImageSimpleDto>>.Failure(e.Message, StatusCodes.Status500InternalServerError);
        }
    }

    public async Task<Image?> GetImage(long id)
    {
        return await imageRepository.GetByIdAsync(id);
    }

    public async Task<bool> DeleteImage(long imageId)
    {
        return await imageRepository.DeleteAsync(imageId);
    }
}