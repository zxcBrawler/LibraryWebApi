using LibraryWebAPI.Data.Dto.Complex;
using Microsoft.AspNetCore.Mvc;
using LibraryWebAPI.Data.Dto.Request;
using LibraryWebAPI.Data.Dto.Simple;
using LibraryWebAPI.Domain.Service;
using LibraryWebAPI.Model;

namespace LibraryWebAPI.Controller
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class BookController(IBookService bookService) : ControllerBase
    {
      
        [HttpGet]
        public async Task<ActionResult<List<BookSimpleDto>>> GetBooks()
        {
            var result = await bookService.GetAllBooksAsync();
            return StatusCode(result.StatusCode, result.IsSuccess ? result.Value : result.ErrorMessage);

        }
        [HttpGet]
        public async Task<ActionResult<List<GenreSimpleDto>>> GetGenres()
        {
            var result = await bookService.GetAllGenresAsync();
            return StatusCode(result.StatusCode, result.IsSuccess ? result.Value : result.ErrorMessage);

        }

        [HttpGet("{id:long}")]
        public async Task<ActionResult<BookComplexDto>> GetBookById(long id)
        {
            var result = await bookService.GetBookByIdAsync(id);
            return StatusCode(result.StatusCode, result.IsSuccess ? result.Value : result.ErrorMessage);
        }

         [HttpPut("{id:long}")]
        public async Task<ActionResult<BookComplexDto>> UpdateBook(long id, [FromBody] AddBookRequestDto book)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await bookService.UpdateBookAsync(id, book);
            return StatusCode(result.StatusCode, result.IsSuccess ? result.Value : result.ErrorMessage);
        }

        [HttpPost]
        public async Task<ActionResult<BookComplexDto>> AddNewBook([FromBody] AddBookRequestDto book)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await bookService.CreateBookAsync(book);
            return StatusCode(result.StatusCode, result.IsSuccess ? result.Value : result.ErrorMessage);
        }

        [HttpDelete("{id:long}")]
        public async Task<ActionResult<bool>> DeleteBook(long id)
        {
            var result = await bookService.DeleteBookAsync(id);
            return StatusCode(result.StatusCode, result.IsSuccess ? result.Value : result.ErrorMessage);
        }
        [HttpDelete("{publisherId:long}/{bookId:long}")]
        public async Task<ActionResult<bool>> DeletePublisherFromBook(long publisherId, long bookId)
        {
            var result = await bookService.DeletePublisherFromBook(publisherId, bookId);
            return StatusCode(result.StatusCode, result.IsSuccess ? result.Value : result.ErrorMessage);
        }
        [HttpPost("{publisherId:long}/{bookId:long}")]
        public async Task<ActionResult<bool>> AddPublisherToBook(long publisherId, long bookId)
        {
            var result = await bookService.AddPublisherToBook(publisherId, bookId);
            return StatusCode(result.StatusCode, result.IsSuccess ? result.Value : result.ErrorMessage);
        }
        [HttpDelete("{authorId:long}/{bookId:long}")]
        public async Task<ActionResult<bool>> DeleteAuthorFromBook(long authorId, long bookId)
        {
            var result = await bookService.DeleteAuthorFromBook(authorId, bookId);
            return StatusCode(result.StatusCode, result.IsSuccess ? result.Value : result.ErrorMessage);
        }
        [HttpPost("{authorId:long}/{bookId:long}")]
        public async Task<ActionResult<bool>> AddAuthorToBook(long authorId, long bookId)
        {
            var result = await bookService.AddAuthorToBook(authorId, bookId);
            return StatusCode(result.StatusCode, result.IsSuccess ? result.Value : result.ErrorMessage);
        }

        [HttpDelete("{genreId:long}/{bookId:long}")]
        public async Task<ActionResult<bool>> DeleteGenreFromBook(long genreId, long bookId)
        {
            var result = await bookService.DeleteGenreFromBook(genreId, bookId);
            return StatusCode(result.StatusCode, result.IsSuccess ? result.Value : result.ErrorMessage);
        }
         [HttpPost("{genreId:long}/{bookId:long}")]
        public async Task<ActionResult<bool>> AddGenreToBook(long genreId, long bookId)
        {
            var result = await bookService.AddGenreToBook(genreId, bookId);
            return StatusCode(result.StatusCode, result.IsSuccess ? result.Value : result.ErrorMessage);
        }
        
    }
}
