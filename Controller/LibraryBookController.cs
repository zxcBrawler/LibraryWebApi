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
    public class LibraryBookController : ControllerBase
    {
        private readonly AppDbContext _context;

        public LibraryBookController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/LibraryBook
        [HttpGet]
        public async Task<ActionResult<IEnumerable<LibraryBook>>> GetLibraryBooks()
        {
            return await _context.LibraryBooks.ToListAsync();
        }

        // GET: api/LibraryBook/5
        [HttpGet("{id}")]
        public async Task<ActionResult<LibraryBook>> GetLibraryBook(long id)
        {
            var libraryBook = await _context.LibraryBooks.FindAsync(id);

            if (libraryBook == null)
            {
                return NotFound();
            }

            return libraryBook;
        }

        // PUT: api/LibraryBook/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutLibraryBook(long id, LibraryBook libraryBook)
        {
            if (id != libraryBook.LibraryId)
            {
                return BadRequest();
            }

            _context.Entry(libraryBook).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!LibraryBookExists(id))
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

        // POST: api/LibraryBook
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<LibraryBook>> PostLibraryBook(LibraryBook libraryBook)
        {
            _context.LibraryBooks.Add(libraryBook);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                if (LibraryBookExists(libraryBook.LibraryId))
                {
                    return Conflict();
                }
                else
                {
                    throw;
                }
            }

            return CreatedAtAction("GetLibraryBook", new { id = libraryBook.LibraryId }, libraryBook);
        }

        // DELETE: api/LibraryBook/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLibraryBook(long id)
        {
            var libraryBook = await _context.LibraryBooks.FindAsync(id);
            if (libraryBook == null)
            {
                return NotFound();
            }

            _context.LibraryBooks.Remove(libraryBook);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool LibraryBookExists(long id)
        {
            return _context.LibraryBooks.Any(e => e.LibraryId == id);
        }
    }
}
