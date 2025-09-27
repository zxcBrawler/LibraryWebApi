using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryWebAPI.Data;
using LibraryWebAPI.Data.Dto.Simple;
using LibraryWebAPI.Domain.Service;
using LibraryWebAPI.Model;

namespace LibraryWebAPI.Controller
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class AuthorController(IAuthorService authorService) : ControllerBase
    {
        // GET: api/Author
        [HttpGet]
        public async Task<ActionResult<List<AuthorSimpleDto>>> GetAuthors()
        {
            var result = await authorService.GetAllAuthorsAsync();
            return StatusCode(result.StatusCode, result.IsSuccess ? result.Value : result.ErrorMessage);
        }

        // GET: api/Author/5
        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetAuthor(long id)
        {
            var result = await authorService.GetAuthorByIdAsync(id);
            return StatusCode(result.StatusCode, result.IsSuccess ? result.Value : result.ErrorMessage);
        }

        // PUT: api/Author/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id:long}")]
        public async Task<IActionResult> PutAuthor(long id, Author author)
        {
            return Ok();
        }

        // POST: api/Author
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Author>> PostAuthor(Author author)
        {
            return Ok();
        }

        // DELETE: api/Author/5
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteAuthor(long id)
        {
            return Ok();
        }

        // GET: api/AuthorBook
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AuthorBook>>> GetAuthorBooks()
        {
            return Ok();
        }

       
        [HttpGet("{id:long}")]
        public async Task<ActionResult<AuthorBook>> GetAuthorBook(long id)
        {
            return Ok();
        }

        // PUT: api/AuthorBook/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id:long}")]
        public async Task<IActionResult> PutAuthorBook(long id, AuthorBook authorBook)
        {
            return Ok();
        }

        // POST: api/AuthorBook
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<AuthorBook>> PostAuthorBook(AuthorBook authorBook)
        {
            return Ok();
            
        }

        // DELETE: api/AuthorBook/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAuthorBook(long id)
        {
            return Ok();
        }

    }
}
