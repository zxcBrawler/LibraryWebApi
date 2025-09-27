using AutoMapper;
using LibraryWebAPI.Data;
using LibraryWebAPI.Data.Dto.Complex;
using LibraryWebAPI.Data.Dto.Request;
using LibraryWebAPI.Data.Dto.Simple;
using LibraryWebAPI.Domain.Repository;
using LibraryWebAPI.Model;

namespace LibraryWebAPI.Domain.Service.Impl;

public class AuthorServiceImpl(AuthorRepository authorRepository, IMapper mapper) : IAuthorService
{
    public async Task<DataState<List<AuthorSimpleDto>>> GetAllAuthorsAsync()
    {
        try
        {
            var authors = await authorRepository.GetAllAsync();
            return DataState<List<AuthorSimpleDto>>.Success(mapper.Map<List<AuthorSimpleDto>>(authors), StatusCodes.Status200OK);
        }
        catch (Exception e)
        {
            return DataState<List<AuthorSimpleDto>>.Failure($"Error getting authors: {e.Message}", StatusCodes.Status500InternalServerError);
        }
       
    }

    public async Task<DataState<AuthorComplexDto>> GetAuthorByIdAsync(long id)
    {
        try
        {
            var author = await authorRepository.GetByIdAsync(id);
            return author == null ? DataState<AuthorComplexDto>.Failure("Author not found.", StatusCodes.Status404NotFound) 
                : DataState<AuthorComplexDto>.Success(mapper.Map<AuthorComplexDto>(author), StatusCodes.Status200OK);

        }
        catch (Exception ex)
        {
            return DataState<AuthorComplexDto>.Failure($"Error getting user with ID {id}: {ex.Message}", StatusCodes.Status500InternalServerError);
        }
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