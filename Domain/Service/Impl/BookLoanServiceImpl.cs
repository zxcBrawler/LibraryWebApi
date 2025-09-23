using AutoMapper;
using LibraryWebAPI.Data;
using LibraryWebAPI.Data.Dto.Complex;
using LibraryWebAPI.Data.Dto.Request;
using LibraryWebAPI.Data.Dto.Simple;
using LibraryWebAPI.Domain.Repository;
using LibraryWebAPI.Model;
using LibraryWebAPI.Model.Enum;

namespace LibraryWebAPI.Domain.Service.Impl;

public class BookLoanServiceImpl(
    BookRepository bookRepository,
    BookLoanRepository bookLoanRepository,
    BookLoanStatusRepository bookLoanStatusRepository,
    UserRepository userRepository,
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

    public async Task<DataState<BookLoanComplexDto>> AddBookLoanAsync(AddBookLoanRequestDto requestDto)
    {
        try
        {
            var initialStatus = await bookLoanStatusRepository.GetStatusByName(BookLoanStatusEnum.Active.ToString());
            if (initialStatus == null)
            {
                return DataState<BookLoanComplexDto>.Failure("Status is not present", StatusCodes.Status404NotFound);
            }
            var currentUser = await userRepository.GetByIdAsync(requestDto.UserId);
            if (currentUser == null)
            {
                return DataState<BookLoanComplexDto>.Failure("User not found", StatusCodes.Status404NotFound);
            }
            var book = await bookRepository.GetByIdAsync(requestDto.BookId);
            if (book == null)
            {
                return DataState<BookLoanComplexDto>.Failure("Book not found", StatusCodes.Status404NotFound);
            }
            
            var dueDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(requestDto.DaysCount));
            var newBookLoan = new BookLoan
            {
                FromDate = DateOnly.FromDateTime(DateTime.UtcNow),
                BookId = requestDto.BookId,
                UserId = requestDto.UserId,
                CurrentStatus = initialStatus,
                User = currentUser,
                Book = book,
                DueDate = dueDate,
            };

            await bookLoanRepository.CreateAsync(newBookLoan);
            
            return DataState<BookLoanComplexDto>.Success(mapper.Map<BookLoanComplexDto>(newBookLoan), StatusCodes.Status201Created);
        }
        catch (Exception e)
        {
          return DataState<BookLoanComplexDto>.Failure(e.Message, StatusCodes.Status400BadRequest);
        }
    }

    public Task<DataState<bool>> UpdateBookLoanAsync(long id, AddBookLoanRequestDto updateRequest)
    {
        throw new NotImplementedException();
    }

    public async Task<DataState<bool>> UpdateBookLoanStatusAsync(long id, long idStatus)
    {
        try
        {
            
            var bookLoan = await bookLoanRepository.GetByIdAsync(id);
            if (bookLoan == null)
            {
                return DataState<bool>.Failure("BookLoan not found", StatusCodes.Status404NotFound);
            }
            
            var newStatus = await bookLoanStatusRepository.GetByIdAsync(idStatus);
            if (newStatus == null)
            {
                return DataState<bool>.Failure("Status is not present", StatusCodes.Status404NotFound);
            }

            if (newStatus.StatusName == BookLoanStatusEnum.Returned.ToString())
            {
                bookLoan.ReturnDate = DateOnly.FromDateTime(DateTime.UtcNow);
            }
            bookLoan.CurrentStatus = newStatus;
            await bookLoanRepository.UpdateAsync(id, bookLoan);
            return DataState<bool>.Success(true, StatusCodes.Status200OK);
        }
        catch (Exception e)
        {
           return DataState<bool>.Failure(e.Message, StatusCodes.Status400BadRequest);
        }
    }

}