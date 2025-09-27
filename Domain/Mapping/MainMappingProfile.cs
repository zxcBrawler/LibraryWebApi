using AutoMapper;
using LibraryWebAPI.Data.Dto.Complex;
using LibraryWebAPI.Data.Dto.Simple;
using LibraryWebAPI.Model;

namespace LibraryWebAPI.Domain.Mapping;

/// <summary>
/// 
/// </summary>
public class MainMappingProfile : Profile
{
    /// <summary>
    /// 
    /// </summary>
    public MainMappingProfile()
    {
        CreateMap<Employee, EmployeeSimpleDto>();
        CreateMap<User, UserSimpleDto>();
        CreateMap<Library, LibrarySimpleDto>();
        CreateMap<Role, RoleSimpleDto>();
        CreateMap<Publisher, PublisherSimpleDto>();
        CreateMap<Publisher, PublisherComplexDto>();
        CreateMap<Genre, GenreSimpleDto>();
        CreateMap<Book, BookSimpleDto>();
        CreateMap<Book, BookComplexDto>();
        CreateMap<BookComplexDto, Book>();
        CreateMap<BookLoan, BookLoanSimpleDto>();
        CreateMap<BookLoan, BookLoanComplexDto>();
        CreateMap<BookLoanStatus, BookLoanStatusSimpleDto>();
        CreateMap<Image, ImageSimpleDto>();
        CreateMap<Author, AuthorSimpleDto>();
        CreateMap<LibraryBook, LibraryBookSimpleDto>();
        CreateMap<GenreSimpleDto, Genre>();
        CreateMap<AuthorSimpleDto, Author>();
        CreateMap<PublisherSimpleDto, Publisher>();
        CreateMap<ImageSimpleDto, Image>();
        CreateMap<LibrarySimpleDto, Library>();
       
    }
}