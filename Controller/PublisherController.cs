using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryWebAPI.Data;
using LibraryWebAPI.Data.Dto.Request;
using LibraryWebAPI.Domain.Service;
using LibraryWebAPI.Model;

namespace LibraryWebAPI.Controller
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class PublisherController(IPublisherService publisherService) : ControllerBase
    {
        // GET: api/Publisher
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Publisher>>> GetPublishers()
        {
            var result = await publisherService.GetAllPublishersAsync();
            return StatusCode(result.StatusCode, result.IsSuccess ? result.Value : result.ErrorMessage);
        }

        // GET: api/Publisher/5
        [HttpGet("{id:long}")]
        public async Task<ActionResult<Publisher>> GetPublisher(long id)
        {
            var result = await publisherService.GetPublisherByIdAsync(id);
            return StatusCode(result.StatusCode, result.IsSuccess ? result.Value : result.ErrorMessage);

        }

        // PUT: api/Publisher/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id:long}")]
        public async Task<IActionResult> PutPublisher(long id, AddPublisherRequestDto publisher)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await publisherService.UpdatePublisherAsync(id, publisher);
            return StatusCode(result.StatusCode, result.IsSuccess ? result.Value : result.ErrorMessage);

        }

        // POST: api/Publisher
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Publisher>> PostPublisher(AddPublisherRequestDto publisher)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await publisherService.CreatePublisherAsync(publisher);
            return StatusCode(result.StatusCode, result.IsSuccess ? result.Value : result.ErrorMessage);
        }

        // DELETE: api/Publisher/5
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeletePublisher(long id)
        {
            var result = await publisherService.DeletePublisherAsync(id);
            return StatusCode(result.StatusCode, result.IsSuccess ? result.Value : result.ErrorMessage);

        }
    }
}
