using AutoMapper;
using LibraryWebAPI.Data;
using LibraryWebAPI.Data.Dto.Complex;
using LibraryWebAPI.Data.Dto.Request;
using LibraryWebAPI.Data.Dto.Simple;
using LibraryWebAPI.Domain.Repository;

namespace LibraryWebAPI.Domain.Service.Impl;

public class BookLoanServiceImpl(
    BookRepository bookRepository,
    BookLoanRepository bookLoanRepository,
    BookLoanStatusRepository bookLoanStatusRepository,
    IMapper mapper
    ) : IBookLoanService
{
    public Task<DataState<List<BookLoanSimpleDto>>> GetAllBookLoansAsync()
    {
        throw new NotImplementedException();
    }

    public Task<DataState<BookLoanComplexDto>> GetBookLoanByIdAsync(long id)
    {
        throw new NotImplementedException();
    }

    public Task<DataState<EmployeeSimpleDto>> AddBookLoanAsync(AddBookLoanRequestDto requestDto)
    {
        throw new NotImplementedException();
    }

    public Task<DataState<bool>> UpdateBookLoanAsync(long id, AddBookLoanRequestDto updateRequest)
    {
        throw new NotImplementedException();
    }

    public Task<DataState<bool>> UpdateBookLoanStatusAsync(long id, UpdateBookLoanStatusDto updateRequest)
    {
        throw new NotImplementedException();
    }

    public Task<DataState<bool>> DeleteEmployeeAsync(long id)
    {
        throw new NotImplementedException();
    }
}