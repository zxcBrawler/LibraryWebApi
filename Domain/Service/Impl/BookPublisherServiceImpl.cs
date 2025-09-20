using AutoMapper;
using LibraryWebAPI.Data;
using LibraryWebAPI.Data.Dto.Request;
using LibraryWebAPI.Domain.Repository;
using LibraryWebAPI.Model;

namespace LibraryWebAPI.Domain.Service.Impl;

public class BookPublisherServiceImpl(BookPublisherRepository bookPublisherRepository,IMapper mapper) : IBookPublisherService
{
    public Task<DataState<Book>> AddBookPublisherAsync(AddBookPublisherRequestDto requestDto)
    {
        throw new NotImplementedException();
    }

    public Task<DataState<bool>> UpdateBookPublishersAsync(long id, AddBookPublisherRequestDto updateRequest)
    {
        throw new NotImplementedException();
    }

    public Task<DataState<bool>> DeleteBookPublisherAsync(long id)
    {
        throw new NotImplementedException();
    }
}