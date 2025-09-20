using LibraryWebAPI.Data;
using LibraryWebAPI.Data.Dto.Simple;
using LibraryWebAPI.Model;

namespace LibraryWebAPI.Domain.Service;

public interface IGenreService
{
    Task<DataState<List<GenreSimpleDto>>> GetAllGenresAsync();
    Task<DataState<GenreSimpleDto>> GetGenreByIdAsync(long id);

}