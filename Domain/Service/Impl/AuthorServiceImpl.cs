using AutoMapper;
using LibraryWebAPI.Data;
using LibraryWebAPI.Data.Dto.Request;
using LibraryWebAPI.Data.Dto.Simple;
using LibraryWebAPI.Domain.Repository;
using LibraryWebAPI.Model;

namespace LibraryWebAPI.Domain.Service.Impl;

public class AuthorServiceImpl(AuthorRepository authorRepository, IMapper mapper) : IAuthorService
{
    public Task<DataState<List<AuthorSimpleDto>>> GetAllAuthorsAsync()
    {
        throw new NotImplementedException();
    }

    public Task<DataState<AuthorSimpleDto>> GetAuthorByIdAsync(long id)
    {
        throw new NotImplementedException();
    }

    public Task<DataState<List<Author>>> GetAuthorsByIdsAsync(List<long> ids)
    {
        throw new NotImplementedException();
    }

    public Task<DataState<AuthorSimpleDto>> CreateAuthorAsync(AddAuthorRequestDto requestDto)
    {
        throw new NotImplementedException();
    }

    public Task<DataState<bool>> UpdateAuthorAsync(long id, AddAuthorRequestDto updateRequest)
    {
        throw new NotImplementedException();
    }

    public Task<DataState<bool>> DeleteAuthorAsync(long id)
    {
        throw new NotImplementedException();
    }
}