using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryWebAPI.Data;
using LibraryWebAPI.Data.Dto.Request;
using LibraryWebAPI.Domain.Service.Facade;
using LibraryWebAPI.Model;

namespace LibraryWebAPI.Controller
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class BookController(IBookActionsFacade bookActionsFacade) : ControllerBase
    {
      
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Book>>> GetBooks()
        {
            return Ok();
        }

        // GET: api/Book/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Book>> GetBook(long id)
        {
            return Ok();
        }

         [HttpPut("{id}")]
        public async Task<IActionResult> PutBook(long id, Book book)
        {
            return Ok();
        }

        [HttpPost]
        public async Task<ActionResult<Book>> AddNewBook([FromBody] AddBookRequestDto book)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await bookActionsFacade.AddBookWithProperties(book);
            return StatusCode(result.StatusCode, result.IsSuccess ? result.Value : result.ErrorMessage);
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteBook(long id)
        {
            return Ok();
        }
     
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookGenre>>> GetBookGenres()
        {
            return Ok();
        }

        [HttpGet("{id:long}")]
        public async Task<ActionResult<BookGenre>> GetBookGenre(long id)
        {
            return Ok();
        }

         [HttpPut("{id:long}")]
        public async Task<IActionResult> PutBookGenre(long id, BookGenre bookGenre)
        {
            return Ok();
        }

        [HttpPost]
        public async Task<ActionResult<BookGenre>> PostBookGenre(BookGenre bookGenre)
        {
            return Ok();
        }

       [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteBookGenre(long id)
        {
            return Ok();
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Genre>>> GetGenres()
        {
            return Ok();
        }

        [HttpGet("{id:long}")]
        public async Task<ActionResult<Genre>> GetGenre(long id)
        {
            return Ok();
        } 
        
        [HttpPut("{id:long}")]
        public async Task<IActionResult> PutGenre(long id, Genre genre)
        {
            return Ok();
        }

        [HttpPost]
        public async Task<ActionResult<Genre>> PostGenre(Genre genre)
        {
            return Ok();
        }


        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteGenre(long id)
        {
            return Ok();
        }

    }
}
