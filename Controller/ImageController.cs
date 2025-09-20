using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryWebAPI.Data;
using LibraryWebAPI.Model;

namespace LibraryWebAPI.Controller
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ImageController(AppDbContext context) : ControllerBase
    {
        // GET: api/Image
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Image>>> GetImages()
        {
            return await context.Images.ToListAsync();
        }

        // GET: api/Image/5
        [HttpGet("{id:long}")]
        public async Task<ActionResult<Image>> GetImage(long id)
        {
            var image = await context.Images.FindAsync(id);

            if (image == null)
            {
                return NotFound();
            }

            return image;
        }

        // PUT: api/Image/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id:long}")]
        public async Task<IActionResult> PutImage(long id, Image image)
        {
            if (id != image.Id)
            {
                return BadRequest();
            }

            context.Entry(image).State = EntityState.Modified;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ImageExists(id))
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

        // POST: api/Image
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Image>> PostImage(Image image)
        {
            context.Images.Add(image);
            await context.SaveChangesAsync();

            return CreatedAtAction("GetImage", new { id = image.Id }, image);
        }

        // DELETE: api/Image/5
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteImage(long id)
        {
            var image = await context.Images.FindAsync(id);
            if (image == null)
            {
                return NotFound();
            }

            context.Images.Remove(image);
            await context.SaveChangesAsync();

            return NoContent();
        }

        private bool ImageExists(long id)
        {
            return context.Images.Any(e => e.Id == id);
        }
    }
}
