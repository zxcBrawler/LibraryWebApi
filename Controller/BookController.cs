using Microsoft.AspNetCore.Mvc;
using LibraryWebAPI.Data.Dto.Request;
using LibraryWebAPI.Domain.Service;
using LibraryWebAPI.Model;

namespace LibraryWebAPI.Controller
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class BookController(IBookService bookService) : ControllerBase
    {
      
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Book>>> GetBooks()
        {
            var result = await bookService.GetAllBooksAsync();
            return StatusCode(result.StatusCode, result.IsSuccess ? result.Value : result.ErrorMessage);

        }

        [HttpGet("{id:long}")]
        public async Task<ActionResult<Book>> GetBookById(long id)
        {
            var result = await bookService.GetBookByIdAsync(id);
            return StatusCode(result.StatusCode, result.IsSuccess ? result.Value : result.ErrorMessage);
        }

         [HttpPut("{id:long}")]
        public async Task<IActionResult> UpdateBook(long id, AddBookRequestDto book)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await bookService.UpdateBookAsync(id, book);
            return StatusCode(result.StatusCode, result.IsSuccess ? result.Value : result.ErrorMessage);
        }

        [HttpPost]
        public async Task<ActionResult<Book>> AddNewBook([FromBody] AddBookRequestDto book)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await bookService.CreateBookAsync(book);
            return StatusCode(result.StatusCode, result.IsSuccess ? result.Value : result.ErrorMessage);
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteBook(long id)
        {
            var result = await bookService.DeleteBookAsync(id);
            return StatusCode(result.StatusCode, result.IsSuccess ? result.Value : result.ErrorMessage);
        }
    }
}
