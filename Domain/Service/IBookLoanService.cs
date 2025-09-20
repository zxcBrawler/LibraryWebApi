using LibraryWebAPI.Data;
using LibraryWebAPI.Data.Dto.Complex;
using LibraryWebAPI.Data.Dto.Request;
using LibraryWebAPI.Data.Dto.Simple;

namespace LibraryWebAPI.Domain.Service;

public interface IBookLoanService
{
    Task<DataState<List<BookLoanSimpleDto>>> GetAllBookLoansAsync();
    Task<DataState<BookLoanComplexDto>> GetBookLoanByIdAsync(long id);
    Task<DataState<EmployeeSimpleDto>> AddBookLoanAsync(AddBookLoanRequestDto requestDto);
    Task<DataState<bool>> UpdateBookLoanAsync(long id, AddBookLoanRequestDto updateRequest);
    Task<DataState<bool>> UpdateBookLoanStatusAsync(long id, UpdateBookLoanStatusDto updateRequest);
    Task<DataState<bool>> DeleteEmployeeAsync(long id);
}