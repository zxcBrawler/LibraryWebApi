using AutoMapper;
using LibraryWebAPI.Data;
using LibraryWebAPI.Data.Dto.Complex;
using LibraryWebAPI.Data.Dto.Request;
using LibraryWebAPI.Data.Dto.Simple;
using LibraryWebAPI.Domain.Repository;
using LibraryWebAPI.Model;

namespace LibraryWebAPI.Domain.Service.Impl;

public class PublisherServiceImpl( PublisherRepository repository, IMapper mapper) : IPublisherService
{
    public async Task<DataState<List<PublisherSimpleDto>>> GetAllPublishersAsync()
    {
        try
        {
            var result = await repository.GetAllAsync();
            return DataState<List<PublisherSimpleDto>>.Success(mapper.Map<List<PublisherSimpleDto>>(result), StatusCodes.Status200OK);
        }
        catch (Exception e)
        {
           return DataState<List<PublisherSimpleDto>>.Failure(e.Message, StatusCodes.Status500InternalServerError);
        }
     
    }

    public async Task<DataState<PublisherComplexDto>> GetPublisherByIdAsync(long id)
    {
        try
        {
            var publisher = await repository.GetByIdAsync(id);
            return publisher == null ? DataState<PublisherComplexDto>.Failure("Publisher not found.", StatusCodes.Status404NotFound) 
                : DataState<PublisherComplexDto>.Success(mapper.Map<PublisherComplexDto>(publisher), StatusCodes.Status200OK);
        }
        catch (Exception e)
        {
            return DataState<PublisherComplexDto>.Failure(e.Message, StatusCodes.Status500InternalServerError);
        }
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