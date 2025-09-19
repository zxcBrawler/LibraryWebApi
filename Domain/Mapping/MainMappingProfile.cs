using AutoMapper;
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
       
    }
}