using AutoMapper;
using LibraryWebAPI.Data;
using LibraryWebAPI.Data.Dto.Simple;
using LibraryWebAPI.Domain.Repository;
using LibraryWebAPI.Model;

namespace LibraryWebAPI.Domain.Service.Impl;

public class GenreServiceImpl(GenreRepository genreRepository, IMapper mapper) : IGenreService
{
    public Task<DataState<List<GenreSimpleDto>>> GetAllGenresAsync()
    {
        throw new NotImplementedException();
    }

    public Task<DataState<GenreSimpleDto>> GetGenreByIdAsync(long id)
    {
        throw new NotImplementedException();
    }

    public Task<DataState<List<Genre>>> GetGenresByIdsAsync(List<long> ids)
    {
        throw new NotImplementedException();
    }
}