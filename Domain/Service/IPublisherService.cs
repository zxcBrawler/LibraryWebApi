using LibraryWebAPI.Data;
using LibraryWebAPI.Data.Dto.Complex;
using LibraryWebAPI.Data.Dto.Request;
using LibraryWebAPI.Data.Dto.Simple;
using LibraryWebAPI.Model;

namespace LibraryWebAPI.Domain.Service;

public interface IPublisherService
{
    Task<DataState<List<PublisherSimpleDto>>> GetAllPublishersAsync();
    Task<DataState<PublisherComplexDto>> GetPublisherByIdAsync(long id);
    Task<DataState<List<Publisher>>> GetPublishersByIdsAsync(List<long> ids);
    Task<DataState<PublisherSimpleDto>> CreatePublisherAsync(AddPublisherRequestDto requestDto);
    Task<DataState<bool>> UpdatePublisherAsync(long id, AddPublisherRequestDto updateRequest);
    Task<DataState<bool>> DeletePublisherAsync(long id);
}