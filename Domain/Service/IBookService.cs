using LibraryWebAPI.Data;
using LibraryWebAPI.Data.Dto.Complex;
using LibraryWebAPI.Data.Dto.Request;
using LibraryWebAPI.Data.Dto.Simple;

namespace LibraryWebAPI.Domain.Service;

public interface IBookService
{
    Task<DataState<List<BookSimpleDto>>> GetAllBooksAsync();
    Task<DataState<List<GenreSimpleDto>>> GetAllGenresAsync();
    Task<DataState<BookComplexDto>> GetBookByIdAsync(long id);
    Task<DataState<BookComplexDto>> CreateBookAsync(AddBookRequestDto requestDto);
    Task<DataState<BookComplexDto>> UpdateBookAsync(long id, AddBookRequestDto requestDto);
    Task<DataState<bool>> DeleteBookAsync(long id);
    Task<DataState<bool>> DeletePublisherFromBook(long publisherId, long bookId);
    Task<DataState<bool>> AddPublisherToBook(long publisherId, long bookId);
    Task<DataState<bool>> DeleteAuthorFromBook(long authorId, long bookId);
    Task<DataState<bool>> AddAuthorToBook(long authorId, long bookId);
    Task<DataState<bool>> DeleteGenreFromBook(long genreId, long bookId);
    Task<DataState<bool>> AddGenreToBook(long genreId, long bookId);
}