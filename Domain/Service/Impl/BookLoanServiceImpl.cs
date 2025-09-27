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
    BookLoanRepository bookLoanRepository,
    BookLoanStatusRepository bookLoanStatusRepository,
    UserRepository userRepository,
    LibraryBookRepository libraryBookRepository,
    IMapper mapper
    ) : IBookLoanService
{
    public async Task<DataState<List<BookLoanComplexDto>>> GetAllBookLoansAsync()
    {
        try
        {
            var result = await bookLoanRepository.GetAllAsync();
            return DataState<List<BookLoanComplexDto>>.Success(mapper.Map<List<BookLoanComplexDto>>(result), StatusCodes.Status200OK);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public Task<DataState<BookLoanComplexDto>> GetBookLoanByIdAsync(long id)
    {
        throw new NotImplementedException();
    }

    public async Task<DataState<BookLoanComplexDto>> AddBookLoanAsync(AddBookLoanRequestDto requestDto)
    {
        try
        {
            var libraryBook = await libraryBookRepository.GetByIdAsync(requestDto.LibraryBookId);
            if (libraryBook == null)
            {
                return DataState<BookLoanComplexDto>.Failure("Library book not found", StatusCodes.Status404NotFound);
            }

            if (libraryBook.Quantity > 0)
            {
                libraryBook.Quantity -= 1;
                await libraryBookRepository.UpdateAsync(requestDto.LibraryBookId, libraryBook);
            }
            else
            {
                return DataState<BookLoanComplexDto>.Failure("All books are taken", StatusCodes.Status400BadRequest);
            }
            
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
            
            var dueDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(requestDto.DaysCount));
            var newBookLoan = new BookLoan
            {
                FromDate = DateOnly.FromDateTime(DateTime.UtcNow),
                LibraryBookId = requestDto.LibraryBookId,
                UserId = requestDto.UserId,
                CurrentStatus = initialStatus,
                User = currentUser,
                DueDate = dueDate,
                LibraryBook = libraryBook,
            };

            await bookLoanRepository.CreateAsync(newBookLoan);
            
            return DataState<BookLoanComplexDto>.Success(mapper.Map<BookLoanComplexDto>(newBookLoan), StatusCodes.Status201Created);
        }
        catch (Exception e)
        {
          return DataState<BookLoanComplexDto>.Failure(e.Message, StatusCodes.Status400BadRequest);
        }
    }

    public async Task<DataState<BookLoanComplexDto>> ReturnBook(long idBookLoan)
    {
        try
        {
            var bookLoan = await bookLoanRepository.GetByIdAsync(idBookLoan);
            if (bookLoan == null)
            {
                return DataState<BookLoanComplexDto>.Failure("Book loan is not present", StatusCodes.Status404NotFound);
            }
            var returnedStatus = await bookLoanStatusRepository.GetStatusByName(BookLoanStatusEnum.Returned.ToString());
            if (returnedStatus == null)
            {
                return DataState<BookLoanComplexDto>.Failure("Status is not present", StatusCodes.Status404NotFound);
            }
            bookLoan.CurrentStatus = returnedStatus;
            bookLoan.ReturnDate = DateOnly.FromDateTime(DateTime.UtcNow);
            await bookLoanRepository.UpdateAsync(idBookLoan, bookLoan);
            var libraryBook = await libraryBookRepository.GetByIdAsync(bookLoan.LibraryBookId);
            if (libraryBook == null)
            {
                return DataState<BookLoanComplexDto>.Failure("Library book not found", StatusCodes.Status404NotFound);
            }
            libraryBook.Quantity += 1;
            await libraryBookRepository.UpdateAsync(bookLoan.LibraryBookId, libraryBook);
            return DataState<BookLoanComplexDto>.Success(mapper.Map<BookLoanComplexDto>(bookLoan), StatusCodes.Status200OK);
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