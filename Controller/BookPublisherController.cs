using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryWebAPI.Data;
using LibraryWebAPI.Model;

namespace LibraryWebAPI.Controller
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class BookPublisherController(AppDbContext context) : ControllerBase
    {
        // GET: api/BookPublisher
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookPublisher>>> GetBookPublishers()
        {
            return await context.BookPublishers.ToListAsync();
        }

        // GET: api/BookPublisher/5
        [HttpGet("{id:long}")]
        public async Task<ActionResult<BookPublisher>> GetBookPublisher(long id)
        {
            var bookPublisher = await context.BookPublishers.FindAsync(id);

            if (bookPublisher == null)
            {
                return NotFound();
            }

            return bookPublisher;
        }

        // PUT: api/BookPublisher/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id:long}")]
        public async Task<IActionResult> PutBookPublisher(long id, BookPublisher bookPublisher)
        {
            if (id != bookPublisher.PublisherId)
            {
                return BadRequest();
            }

            context.Entry(bookPublisher).State = EntityState.Modified;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BookPublisherExists(id))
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

        // POST: api/BookPublisher
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<BookPublisher>> PostBookPublisher(BookPublisher bookPublisher)
        {
            context.BookPublishers.Add(bookPublisher);
            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                if (BookPublisherExists(bookPublisher.PublisherId))
                {
                    return Conflict();
                }
                else
                {
                    throw;
                }
            }

            return CreatedAtAction("GetBookPublisher", new { id = bookPublisher.PublisherId }, bookPublisher);
        }

        // DELETE: api/BookPublisher/5
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteBookPublisher(long id)
        {
            var bookPublisher = await context.BookPublishers.FindAsync(id);
            if (bookPublisher == null)
            {
                return NotFound();
            }

            context.BookPublishers.Remove(bookPublisher);
            await context.SaveChangesAsync();

            return NoContent();
        }

        private bool BookPublisherExists(long id)
        {
            return context.BookPublishers.Any(e => e.PublisherId == id);
        }
    }
}
