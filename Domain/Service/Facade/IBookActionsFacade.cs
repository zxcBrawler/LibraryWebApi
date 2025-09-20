using LibraryWebAPI.Data;
using LibraryWebAPI.Data.Dto.Complex;
using LibraryWebAPI.Data.Dto.Request;

namespace LibraryWebAPI.Domain.Service.Facade;

public interface IBookActionsFacade
{
    Task<DataState<BookComplexDto>> AddBookWithProperties (AddBookRequestDto dto);
}