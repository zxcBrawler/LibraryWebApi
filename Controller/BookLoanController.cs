using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryWebAPI.Data;
using LibraryWebAPI.Data.Dto.Request;
using LibraryWebAPI.Domain.Service;
using LibraryWebAPI.Model;
using LibraryWebAPI.Model.Enum;

namespace LibraryWebAPI.Controller
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class BookLoanController(IBookLoanService bookLoanService) : ControllerBase
    {
        // GET: api/BookLoan
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookLoan>>> GetBookLoans()
        {
            var result = await bookLoanService.GetAllBookLoansAsync();
            return StatusCode(result.StatusCode, result.IsSuccess ? result.Value : result.ErrorMessage);
        }

        // GET: api/BookLoan/5
        [HttpGet("{id:long}")]
        public async Task<ActionResult<BookLoan>> GetBookLoan(long id)
        {
            var result = await bookLoanService.GetBookLoanByIdAsync(id);
            return StatusCode(result.StatusCode, result.IsSuccess ? result.Value : result.ErrorMessage);
        }
        [HttpPost]
        public async Task<IActionResult> AddBookLoan([FromBody] AddBookLoanRequestDto requestDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await bookLoanService.AddBookLoanAsync(requestDto);
            return StatusCode(result.StatusCode, result.IsSuccess ? result.Value : result.ErrorMessage);
        }

        [HttpPut("{id:long}/{idStatus:long}")]
        public async Task<IActionResult> UpdateBookLoanStatus(long id, long idStatus)
        {
            var result = await bookLoanService.UpdateBookLoanStatusAsync(id, idStatus);
            return StatusCode(result.StatusCode, result.IsSuccess ? result.Value : result.ErrorMessage);
        }
        [HttpPut("{idBookLoan:long}")]
        public async Task<IActionResult> ReturnBook(long idBookLoan)
        {
            var result = await bookLoanService.ReturnBook(idBookLoan);
            return StatusCode(result.StatusCode, result.IsSuccess ? result.Value : result.ErrorMessage);
        }
    }
}
