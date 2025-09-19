using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryWebAPI.Data;
using LibraryWebAPI.Model;

namespace LibraryWebAPI.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookGenreController(AppDbContext context) : ControllerBase
    {
        // GET: api/BookGenre
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookGenre>>> GetBookGenres()
        {
            return await context.BookGenres.ToListAsync();
        }

        // GET: api/BookGenre/5
        [HttpGet("{id}")]
        public async Task<ActionResult<BookGenre>> GetBookGenre(long id)
        {
            var bookGenre = await context.BookGenres.FindAsync(id);

            if (bookGenre == null)
            {
                return NotFound();
            }

            return bookGenre;
        }

        // PUT: api/BookGenre/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutBookGenre(long id, BookGenre bookGenre)
        {
            if (id != bookGenre.GenreId)
            {
                return BadRequest();
            }

            context.Entry(bookGenre).State = EntityState.Modified;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BookGenreExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/BookGenre
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<BookGenre>> PostBookGenre(BookGenre bookGenre)
        {
            context.BookGenres.Add(bookGenre);
            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                if (BookGenreExists(bookGenre.GenreId))
                {
                    return Conflict();
                }
                else
                {
                    throw;
                }
            }

            return CreatedAtAction("GetBookGenre", new { id = bookGenre.GenreId }, bookGenre);
        }

        // DELETE: api/BookGenre/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBookGenre(long id)
        {
            var bookGenre = await context.BookGenres.FindAsync(id);
            if (bookGenre == null)
            {
                return NotFound();
            }

            context.BookGenres.Remove(bookGenre);
            await context.SaveChangesAsync();

            return NoContent();
        }

        private bool BookGenreExists(long id)
        {
            return context.BookGenres.Any(e => e.GenreId == id);
        }
    }
}
