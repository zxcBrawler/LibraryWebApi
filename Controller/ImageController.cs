using Microsoft.AspNetCore.Mvc;
using LibraryWebAPI.Data.Dto.Simple;
using LibraryWebAPI.Domain.Service;

namespace LibraryWebAPI.Controller
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ImageController(IImageService imageService) : ControllerBase
    {
        [HttpGet("{id:long}")]
        public async Task<ActionResult> GetImage(long id)
        {
            var result = await imageService.GetImage(id);
            if (result == null)
            {
                return NotFound();
            }
            return File(result.ImageData, result.MimeType, result.FileName);
        }
        [HttpPost("{bookId:long}")]
        public async Task<ActionResult<ImageSimpleDto>> UploadImage(IFormFile file, long bookId)
        {
            var result = await imageService.UploadImage(file, bookId);
            return StatusCode(result.StatusCode, result.IsSuccess ? result.Value : result.ErrorMessage);
        }
        
        [HttpGet("{bookId:long}")]
        public async Task<ActionResult<List<ImageSimpleDto>>> GetBookImages(long bookId)
        {
           var images = await imageService.GetBookImages(bookId);
           return StatusCode(images.StatusCode, images.IsSuccess ? images.Value : images.ErrorMessage);
        }
        
        
        [HttpDelete("{id:long}")]
        public async Task<ActionResult> DeleteImage(long id)
        {
            var isDeleted = await imageService.DeleteImage(id);
            return Ok(isDeleted);
        }
    }
}
