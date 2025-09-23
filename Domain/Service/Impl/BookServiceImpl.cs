using AutoMapper;
using LibraryWebAPI.Data;
using LibraryWebAPI.Data.Dto.Complex;
using LibraryWebAPI.Data.Dto.Request;
using LibraryWebAPI.Data.Dto.Simple;
using LibraryWebAPI.Domain.Repository;
using LibraryWebAPI.Model;

namespace LibraryWebAPI.Domain.Service.Impl;

public class BookServiceImpl(
    BookRepository bookRepository,
    GenreRepository genreRepository,
    PublisherRepository publisherRepository,
    AuthorRepository authorRepository,
    IMapper mapper
    ) : IBookService
{
    public async Task<DataState<List<BookSimpleDto>>> GetAllBooksAsync()
    {
        try
        {
            var books = await bookRepository.GetAllAsync();
            var bookSimpleDtos = books.Select(mapper.Map<BookSimpleDto>).ToList();
            return DataState<List<BookSimpleDto>>.Success(bookSimpleDtos, StatusCodes.Status200OK);
        }
        catch (Exception ex)
        {
            return DataState<List<BookSimpleDto>>.Failure($"Error getting all books: {ex.Message}", StatusCodes.Status500InternalServerError);
        }
    }

    public async Task<DataState<BookComplexDto>> GetBookByIdAsync(long id)
    {
        try
        {
            var book = await bookRepository.GetByIdAsync(id);
            return book == null ? DataState<BookComplexDto>.Failure("Book not found.", StatusCodes.Status404NotFound) 
                : DataState<BookComplexDto>.Success(mapper.Map<BookComplexDto>(book), StatusCodes.Status200OK);
        }
        catch (Exception ex)
        {
            return DataState<BookComplexDto>.Failure($"Error getting book with ID {id}: {ex.Message}", StatusCodes.Status500InternalServerError);
        }
    }

    public async Task<DataState<BookComplexDto>> CreateBookAsync(AddBookRequestDto requestDto)
    {
        try
        {
            var genres = await genreRepository.GetGenresByIdsAsync(requestDto.GenresId);
            var publishers = await publisherRepository.GetPublishersByIdsAsync(requestDto.PublishersId);
            var authors = await authorRepository.GetAuthorsByIdsAsync(requestDto.AuthorsId);
            
            var newBook = new Book
            {
                Title = requestDto.Title,
                BookDescription = requestDto.BookDescription,
                PageCount = requestDto.PageCount,
                UnitPrice = requestDto.UnitPrice,
                PublishDate = requestDto.PublishDate,
                Authors = authors,
                Publishers = publishers,
                Genres = genres
            };
           await bookRepository.CreateAsync(newBook);
           return DataState<BookComplexDto>.Success(mapper.Map<BookComplexDto>(newBook), StatusCodes.Status201Created);
        }
        catch (Exception e)
        {
            return DataState<BookComplexDto>.Failure(e.Message, StatusCodes.Status400BadRequest);
        }
    }

    public Task<DataState<BookComplexDto>> UpdateBookAsync(long id, AddBookRequestDto requestDto)
    {
        throw new NotImplementedException();
    }

    public Task<DataState<bool>> DeleteBookAsync(long id)
    {
        throw new NotImplementedException();
    }
}