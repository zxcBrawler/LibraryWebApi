using AutoMapper;
using LibraryWebAPI.Data;
using LibraryWebAPI.Data.Dto.Request;
using LibraryWebAPI.Data.Dto.Simple;
using LibraryWebAPI.Domain.Repository;
using LibraryWebAPI.Model;

namespace LibraryWebAPI.Domain.Service.Impl;

public class PublisherServiceImpl( PublisherRepository repository, IMapper mapper) : IPublisherService
{
    public Task<DataState<List<Publisher>>> GetAllPublishersAsync()
    {
        throw new NotImplementedException();
    }

    public Task<DataState<Publisher>> GetPublisherByIdAsync(long id)
    {
        throw new NotImplementedException();
    }

    public Task<DataState<List<Publisher>>> GetPublishersByIdsAsync(List<long> ids)
    {
        throw new NotImplementedException();
    }

    public Task<DataState<PublisherSimpleDto>> CreatePublisherAsync(AddPublisherRequestDto requestDto)
    {
        throw new NotImplementedException();
    }

    public Task<DataState<bool>> UpdatePublisherAsync(long id, AddPublisherRequestDto updateRequest)
    {
        throw new NotImplementedException();
    }

    public Task<DataState<bool>> DeletePublisherAsync(long id)
    {
        throw new NotImplementedException();
    }
}