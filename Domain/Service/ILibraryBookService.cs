using LibraryWebAPI.Data;
using LibraryWebAPI.Data.Dto.Simple;

namespace LibraryWebAPI.Domain.Service;

public interface ILibraryBookService
{
    Task<DataState<List<LibraryBookSimpleDto>>> GetBooksFromLibrary();
}