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

    public async Task<DataState<List<GenreSimpleDto>>> GetAllGenresAsync()
    {
        try
        {
            var genres = await genreRepository.GetAllAsync();
            return DataState<List<GenreSimpleDto>>.Success(mapper.Map<List<GenreSimpleDto>>(genres), StatusCodes.Status200OK);
        }
        catch (Exception ex)
        {
            return DataState<List<GenreSimpleDto>>.Failure($"Error getting all genres: {ex.Message}", StatusCodes.Status500InternalServerError);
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

    public async Task<DataState<BookComplexDto>> UpdateBookAsync(long id, AddBookRequestDto requestDto)
    {
        try
        {
            var book = await bookRepository.GetByIdAsync(id);
            book.Title = requestDto.Title;
            book.BookDescription = requestDto.BookDescription;
            book.PageCount = requestDto.PageCount;
            book.UnitPrice = requestDto.UnitPrice;
            book.PublishDate = requestDto.PublishDate;
            
            await bookRepository.UpdateAsync(id, book);
            return DataState<BookComplexDto>.Success(mapper.Map<BookComplexDto>(book), StatusCodes.Status200OK);
        }
        catch (Exception e)
        {
            return DataState<BookComplexDto>.Failure(e.Message, StatusCodes.Status400BadRequest);
        }
        
    }

    public Task<DataState<bool>> DeleteBookAsync(long id)
    {
        throw new NotImplementedException();
    }

    public async Task<DataState<bool>> DeletePublisherFromBook(long publisherId, long bookId)
    {
        try
        {
            var book = await bookRepository.GetByIdAsync(bookId);
            if (book == null) return DataState<bool>.Failure("Book not found.", StatusCodes.Status404NotFound);
            var publisher = await publisherRepository.GetByIdAsync(publisherId);
            if (publisher == null) return DataState<bool>.Failure("Publisher not found.", StatusCodes.Status404NotFound);
            book.Publishers.Remove(publisher);
            await bookRepository.UpdateAsync(bookId, book);
            return DataState<bool>.Success(true, StatusCodes.Status200OK);
        }
        catch (Exception e)
        {
            return DataState<bool>.Failure(e.Message, StatusCodes.Status400BadRequest);
        }
    }

    public async Task<DataState<bool>> AddPublisherToBook(long publisherId, long bookId)
    {
        try
        {
            var book = await bookRepository.GetByIdAsync(bookId);
            if (book == null) return DataState<bool>.Failure("Book not found.", StatusCodes.Status404NotFound);
            var publisher = await publisherRepository.GetByIdAsync(publisherId);
            if (publisher == null) return DataState<bool>.Failure("Publisher not found.", StatusCodes.Status404NotFound);
            book.Publishers.Add(publisher);
            await bookRepository.UpdateAsync(bookId, book);
            return DataState<bool>.Success(true, StatusCodes.Status200OK);
        }
        catch (Exception e)
        {
            return DataState<bool>.Failure(e.Message, StatusCodes.Status400BadRequest);
        }
    }

    public async Task<DataState<bool>> DeleteAuthorFromBook(long authorId, long bookId)
    {
        try
        {
            var book = await bookRepository.GetByIdAsync(bookId);
            if (book == null) return DataState<bool>.Failure("Book not found.", StatusCodes.Status404NotFound);
            var author = await authorRepository.GetByIdAsync(authorId);
            if (author == null) return DataState<bool>.Failure("Author not found.", StatusCodes.Status404NotFound);
            book.Authors.Remove(author);
            await bookRepository.UpdateAsync(bookId, book);
            return DataState<bool>.Success(true, StatusCodes.Status200OK);
        }
        catch (Exception e)
        {
            return DataState<bool>.Failure(e.Message, StatusCodes.Status400BadRequest);
        }
    }

    public async Task<DataState<bool>> AddAuthorToBook(long authorId, long bookId)
    {
        try
        {
            var book = await bookRepository.GetByIdAsync(bookId);
            if (book == null) return DataState<bool>.Failure("Book not found.", StatusCodes.Status404NotFound);
            var author = await authorRepository.GetByIdAsync(authorId);
            if (author == null) return DataState<bool>.Failure("Author not found.", StatusCodes.Status404NotFound);
            book.Authors.Add(author);
            await bookRepository.UpdateAsync(bookId, book);
            return DataState<bool>.Success(true, StatusCodes.Status200OK);
        }
        catch (Exception e)
        {
            return DataState<bool>.Failure(e.Message, StatusCodes.Status400BadRequest);      
        }
    }

    public async Task<DataState<bool>> DeleteGenreFromBook(long genreId, long bookId)
    {
        try
        {
            var book = await bookRepository.GetByIdAsync(bookId);
            if (book == null) return DataState<bool>.Failure("Book not found.", StatusCodes.Status404NotFound);
            var genre = await genreRepository.GetByIdAsync(genreId);
            if (genre == null) return DataState<bool>.Failure("Genre not found.", StatusCodes.Status404NotFound);
            book.Genres.Remove(genre);
            await bookRepository.UpdateAsync(bookId, book);
            return DataState<bool>.Success(true, StatusCodes.Status200OK);
        }
        catch (Exception e)
        {
           return DataState<bool>.Failure(e.Message, StatusCodes.Status400BadRequest);
        }
    }

    public async Task<DataState<bool>> AddGenreToBook(long genreId, long bookId)
    {
        try
        {
            var book = await bookRepository.GetByIdAsync(bookId);
            if (book == null) return DataState<bool>.Failure("Book not found.", StatusCodes.Status404NotFound);
            var genre = await genreRepository.GetByIdAsync(genreId);
            if(genre == null) return DataState<bool>.Failure("Genre not found.", StatusCodes.Status404NotFound);
            book.Genres.Add(genre);
            await bookRepository.UpdateAsync(bookId, book);
            return DataState<bool>.Success(true, StatusCodes.Status200OK);
        }
        catch (Exception e)
        {
            return DataState<bool>.Failure(e.Message, StatusCodes.Status400BadRequest);
        }
    }
}