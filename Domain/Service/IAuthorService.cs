using LibraryWebAPI.Data;
using LibraryWebAPI.Data.Dto.Complex;
using LibraryWebAPI.Data.Dto.Request;
using LibraryWebAPI.Data.Dto.Simple;
using LibraryWebAPI.Model;

namespace LibraryWebAPI.Domain.Service;

public interface IAuthorService
{
    Task<DataState<List<AuthorSimpleDto>>> GetAllAuthorsAsync();
    Task<DataState<AuthorComplexDto>> GetAuthorByIdAsync(long id);
    Task<DataState<List<Author>>> GetAuthorsByIdsAsync(List<long> ids);
    Task<DataState<AuthorSimpleDto>> CreateAuthorAsync(AddAuthorRequestDto requestDto);
    Task<DataState<bool>> UpdateAuthorAsync(long id, AddAuthorRequestDto updateRequest);
    Task<DataState<bool>> DeleteAuthorAsync(long id);
}