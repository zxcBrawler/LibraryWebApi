using LibraryWebAPI.Data;
using LibraryWebAPI.Data.Dto.Complex;
using LibraryWebAPI.Data.Dto.Request;
using LibraryWebAPI.Data.Dto.Simple;
using LibraryWebAPI.Model.Enum;

namespace LibraryWebAPI.Domain.Service;

public interface IBookLoanService
{
    Task<DataState<List<BookLoanComplexDto>>> GetAllBookLoansAsync();
    Task<DataState<BookLoanComplexDto>> GetBookLoanByIdAsync(long id);
    Task<DataState<BookLoanComplexDto>> AddBookLoanAsync(AddBookLoanRequestDto requestDto);
    Task<DataState<BookLoanComplexDto>> ReturnBook(long idBookLoan);
    Task<DataState<bool>> UpdateBookLoanAsync(long id, AddBookLoanRequestDto updateRequest);
    Task<DataState<bool>> UpdateBookLoanStatusAsync(long id, long idStatus);

}