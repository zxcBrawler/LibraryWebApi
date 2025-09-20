using AutoMapper;
using LibraryWebAPI.Data;
using LibraryWebAPI.Data.Dto.Complex;
using LibraryWebAPI.Data.Dto.Request;

namespace LibraryWebAPI.Domain.Service.Facade;

public class BookActionsFacadeImpl(
    IAuthorService authorService,
    IPublisherService publisherService,
    IGenreService genreService,
    IBookPublisherService bookPublisherService,
    IBookService bookService,
    IUserService userService,
    IMapper mapper
    ) : IBookActionsFacade
{
    public async Task<DataState<BookComplexDto>> AddBookWithProperties(AddBookRequestDto dto)
    {
        return await bookService.CreateBookAsync(dto);
    }
}