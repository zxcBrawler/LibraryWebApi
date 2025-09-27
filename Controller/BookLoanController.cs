using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryWebAPI.Data;
using LibraryWebAPI.Data.Dto.Complex;
using LibraryWebAPI.Data.Dto.Request;
using LibraryWebAPI.Data.Dto.Simple;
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
        public async Task<ActionResult<List<BookLoanSimpleDto>>> GetBookLoans()
        {
            var result = await bookLoanService.GetAllBookLoansAsync();
            return StatusCode(result.StatusCode, result.IsSuccess ? result.Value : result.ErrorMessage);
        }

        // GET: api/BookLoan/5
        [HttpGet("{id:long}")]
        public async Task<ActionResult<BookLoanComplexDto>> GetBookLoan(long id)
        {
            var result = await bookLoanService.GetBookLoanByIdAsync(id);
            return StatusCode(result.StatusCode, result.IsSuccess ? result.Value : result.ErrorMessage);
        }
        [HttpPost]
        public async Task<ActionResult<BookLoanComplexDto>> AddBookLoan([FromBody] AddBookLoanRequestDto requestDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await bookLoanService.AddBookLoanAsync(requestDto);
            return StatusCode(result.StatusCode, result.IsSuccess ? result.Value : result.ErrorMessage);
        }

        [HttpPut("{id:long}/{idStatus:long}")]
        public async Task<ActionResult<bool>> UpdateBookLoanStatus(long id, long idStatus)
        {
            var result = await bookLoanService.UpdateBookLoanStatusAsync(id, idStatus);
            return StatusCode(result.StatusCode, result.IsSuccess ? result.Value : result.ErrorMessage);
        }
        [HttpPut("{idBookLoan:long}")]
        public async Task<ActionResult<bool>> ReturnBook(long idBookLoan)
        {
            var result = await bookLoanService.ReturnBook(idBookLoan);
            return StatusCode(result.StatusCode, result.IsSuccess ? result.Value : result.ErrorMessage);
        }
    }
}
