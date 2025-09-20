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
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class PublisherController(AppDbContext context) : ControllerBase
    {
        // GET: api/Publisher
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Publisher>>> GetPublishers()
        {
            return await context.Publishers.ToListAsync();
        }

        // GET: api/Publisher/5
        [HttpGet("{id:long}")]
        public async Task<ActionResult<Publisher>> GetPublisher(long id)
        {
            var publisher = await context.Publishers.FindAsync(id);

            if (publisher == null)
            {
                return NotFound();
            }

            return publisher;
        }

        // PUT: api/Publisher/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id:long}")]
        public async Task<IActionResult> PutPublisher(long id, Publisher publisher)
        {
            if (id != publisher.Id)
            {
                return BadRequest();
            }

            context.Entry(publisher).State = EntityState.Modified;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PublisherExists(id))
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

        // POST: api/Publisher
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Publisher>> PostPublisher(Publisher publisher)
        {
            context.Publishers.Add(publisher);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetPublisher", new { id = publisher.Id }, publisher);
        }

        // DELETE: api/Publisher/5
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeletePublisher(long id)
        {
            var publisher = await context.Publishers.FindAsync(id);
            if (publisher == null)
            {
                return NotFound();
            }

            context.Publishers.Remove(publisher);
            await context.SaveChangesAsync();

            return NoContent();
        }

        private bool PublisherExists(long id)
        {
            return context.Publishers.Any(e => e.Id == id);
        }
    }
}
