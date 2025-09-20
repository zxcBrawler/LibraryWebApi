using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryWebAPI.Data;
using LibraryWebAPI.Model;

namespace LibraryWebAPI.Controller
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class BookLoanController(AppDbContext context) : ControllerBase
    {
        // GET: api/BookLoan
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookLoan>>> GetBookLoans()
        {
            return await context.BookLoans.ToListAsync();
        }

        // GET: api/BookLoan/5
        [HttpGet("{id:long}")]
        public async Task<ActionResult<BookLoan>> GetBookLoan(long id)
        {
            var bookLoan = await context.BookLoans.FindAsync(id);

            if (bookLoan == null)
            {
                return NotFound();
            }

            return bookLoan;
        }

        // PUT: api/BookLoan/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id:long}")]
        public async Task<IActionResult> PutBookLoan(long id, BookLoan bookLoan)
        {
            if (id != bookLoan.Id)
            {
                return BadRequest();
            }

            context.Entry(bookLoan).State = EntityState.Modified;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BookLoanExists(id))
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

        // POST: api/BookLoan
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<BookLoan>> PostBookLoan(BookLoan bookLoan)
        {
            context.BookLoans.Add(bookLoan);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetBookLoan", new { id = bookLoan.Id }, bookLoan);
        }

        // DELETE: api/BookLoan/5
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteBookLoan(long id)
        {
            var bookLoan = await context.BookLoans.FindAsync(id);
            if (bookLoan == null)
            {
                return NotFound();
            }

            context.BookLoans.Remove(bookLoan);
            await context.SaveChangesAsync();

            return NoContent();
        }

        private bool BookLoanExists(long id)
        {
            return context.BookLoans.Any(e => e.Id == id);
        }
    }
}
