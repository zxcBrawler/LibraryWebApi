using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryWebAPI.Data;
using LibraryWebAPI.Model;

namespace LibraryWebAPI.Controller
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class LibraryController(AppDbContext context) : ControllerBase
    {
        // GET: api/Library
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Library>>> GetLibraries()
        {
            return await context.Libraries.Include(e => e.Employees).ToListAsync();
        }

        // GET: api/Library/5
        [HttpGet("{id:long}")]
        public async Task<ActionResult<Library>> GetLibrary(long id)
        {
            var library = await context.Libraries.FindAsync(id);

            if (library == null)
            {
                return NotFound();
            }

            return library;
        }

        // PUT: api/Library/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id:long}")]
        public async Task<IActionResult> PutLibrary(long id, Library library)
        {
            if (id != library.Id)
            {
                return BadRequest();
            }

            context.Entry(library).State = EntityState.Modified;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!LibraryExists(id))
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

        // POST: api/Library
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Library>> PostLibrary(Library library)
        {
            context.Libraries.Add(library);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetLibrary", new { id = library.Id }, library);
        }

        // DELETE: api/Library/5
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteLibrary(long id)
        {
            var library = await context.Libraries.FindAsync(id);
            if (library == null)
            {
                return NotFound();
            }

            context.Libraries.Remove(library);
            await context.SaveChangesAsync();

            return NoContent();
        }
        // GET: api/LibraryBook
        [HttpGet]
        public async Task<ActionResult<IEnumerable<LibraryBook>>> GetLibraryBooks()
        {
            return await context.LibraryBooks.ToListAsync();
        }

        // GET: api/LibraryBook/5
        [HttpGet("{id:long}")]
        public async Task<ActionResult<LibraryBook>> GetLibraryBook(long id)
        {
            var libraryBook = await context.LibraryBooks.FindAsync(id);

            if (libraryBook == null)
            {
                return NotFound();
            }

            return libraryBook;
        }

       
        [HttpPut("{id:long}")]
        public async Task<IActionResult> PutLibraryBook(long id, LibraryBook libraryBook)
        {
            if (id != libraryBook.LibraryId)
            {
                return BadRequest();
            }

            context.Entry(libraryBook).State = EntityState.Modified;

            try
            {
                await context.SaveChangesAsync();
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
            context.LibraryBooks.Add(libraryBook);
            try
            {
                await context.SaveChangesAsync();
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
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteLibraryBook(long id)
        {
            var libraryBook = await context.LibraryBooks.FindAsync(id);
            if (libraryBook == null)
            {
                return NotFound();
            }

            context.LibraryBooks.Remove(libraryBook);
            await context.SaveChangesAsync();

            return NoContent();
        }

        private bool LibraryBookExists(long id)
        {
            return context.LibraryBooks.Any(e => e.LibraryId == id);
        }

        private bool LibraryExists(long id)
        {
            return context.Libraries.Any(e => e.Id == id);
        }
    }
}
