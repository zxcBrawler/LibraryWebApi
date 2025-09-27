using AutoMapper;
using LibraryWebAPI.Data;
using LibraryWebAPI.Data.Dto.Simple;
using LibraryWebAPI.Domain.Repository;

namespace LibraryWebAPI.Domain.Service.Impl;

public class LibraryBookServiceImpl(LibraryBookRepository libraryBookRepository, EmployeeRepository employeeRepository, IMapper mapper) : ILibraryBookService
{
    public async Task<DataState<List<LibraryBookSimpleDto>>> GetBooksFromLibrary()
    {
        try
        {
            var resultList = await libraryBookRepository.GetBooksFromLibrary();
            return DataState<List<LibraryBookSimpleDto>>.Success(mapper.Map<List<LibraryBookSimpleDto>>(resultList), StatusCodes.Status200OK);
        }
        catch (Exception e)
        {
            return DataState<List<LibraryBookSimpleDto>>.Failure(e.Message, StatusCodes.Status500InternalServerError);
        }
    }
}