using LibraryWebAPI.Data;
using LibraryWebAPI.Data.Dto.Request;
using LibraryWebAPI.Model;

namespace LibraryWebAPI.Domain.Service;

public interface IBookPublisherService
{
    Task<DataState<Book>> AddBookPublisherAsync(AddBookPublisherRequestDto requestDto);
    Task<DataState<bool>> UpdateBookPublishersAsync(long id, AddBookPublisherRequestDto updateRequest);
    Task<DataState<bool>> DeleteBookPublisherAsync(long id);
}