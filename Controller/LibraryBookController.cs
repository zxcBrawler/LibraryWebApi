using LibraryWebAPI.Domain.Service;
using Microsoft.AspNetCore.Mvc;

namespace LibraryWebAPI.Controller;

[Route("api/[controller]/[action]")]
[ApiController]
public class LibraryBookController(ILibraryBookService libraryBookService) : BasicController
{
    [HttpGet]
    public async Task<IActionResult> GetBooksFromLibrary()
    {
        var result = await libraryBookService.GetBooksFromLibrary();
        return StatusCode(result.StatusCode, result.IsSuccess ? result.Value : result.ErrorMessage); 
    }
}