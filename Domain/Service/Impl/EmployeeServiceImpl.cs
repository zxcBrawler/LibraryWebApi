using AutoMapper;
using LibraryWebAPI.Data;
using LibraryWebAPI.Data.Dto.Request;
using LibraryWebAPI.Data.Dto.Simple;
using LibraryWebAPI.Domain.Repository;
using LibraryWebAPI.Model;
using LibraryWebAPI.Security;
using LibraryWebAPI.Utils;

namespace LibraryWebAPI.Domain.Service.Impl;

public class EmployeeServiceImpl(
    EmployeeRepository employeeRepository, 
    UserRepository userRepository, 
    RoleRepository roleRepository, 
    LibraryRepository libraryRepository,
    IMapper mapper) : IEmployeeService
{
    public async Task<DataState<List<EmployeeSimpleDto>>> GetAllEmployeesAsync()
    {
        try
        {
            var users = await employeeRepository.GetAllAsync();
            var employeeSimpleDtos = users.Select(mapper.Map<EmployeeSimpleDto>).ToList();
            return DataState<List<EmployeeSimpleDto>>.Success(employeeSimpleDtos, StatusCodes.Status200OK);
        }
        catch (Exception ex)
        {
            return DataState<List<EmployeeSimpleDto>>.Failure($"Error getting all employees: {ex.Message}", StatusCodes.Status500InternalServerError);
        }
    }

    public async Task<DataState<EmployeeSimpleDto>> GetEmployeeByIdAsync(long id)
    {
        try
        {
            var user = await employeeRepository.GetByIdAsync(id);
            return user == null ? DataState<EmployeeSimpleDto>.Failure("Employee not found.", StatusCodes.Status404NotFound) 
                : DataState<EmployeeSimpleDto>.Success(mapper.Map<EmployeeSimpleDto>(user), StatusCodes.Status200OK);
        }
        catch (Exception ex)
        {
            return DataState<EmployeeSimpleDto>.Failure($"Error getting user with ID {id}: {ex.Message}", StatusCodes.Status500InternalServerError);
        }
    }

    public async Task<DataState<EmployeeSimpleDto>> CreateEmployeeAsync(AddEmployeeRequestDto requestDto)
    {
        try
        {
            var role = await roleRepository.GetByIdAsync(requestDto.RoleId);
            if (role == null)
            {
                return DataState<EmployeeSimpleDto>.Failure("Role not found.", StatusCodes.Status404NotFound);
            }
            var library = await libraryRepository.GetByIdAsync(requestDto.LibraryId);
            if (library == null)
            {
                return DataState<EmployeeSimpleDto>.Failure("Library not found.", StatusCodes.Status404NotFound);
            }
            var user = new User
            {
                LastName = requestDto.LastName,
                Email = requestDto.Email,
                RoleId = role.Id,
                Role = role,
                FirstName = requestDto.FirstName,
                PhoneNumber = requestDto.PhoneNumber,
                PasswordHash = PasswordHasher.HashPassword(requestDto.Password),
                
            };
            var createdUser =  await userRepository.CreateAsync(user);
            var employee = new Employee
            {
               
                EmployeeNumber = requestDto.EmployeeNumber,
                UserId = createdUser.Id,
                User = createdUser,
                LibraryId = requestDto.LibraryId,
                Library = library,
                DateOfBirth = requestDto.DateOfBirth,
            };
          

            await employeeRepository.CreateAsync(employee);
            return DataState<EmployeeSimpleDto>.Success(mapper.Map<EmployeeSimpleDto>(employee), StatusCodes.Status201Created);
        }
        catch (Exception ex)
        {
            return DataState<EmployeeSimpleDto>.Failure($"Error creating user: {ex.Message}", StatusCodes.Status500InternalServerError);
        }
    }

    public Task<DataState<bool>> UpdateEmployeeAsync(long id, AddEmployeeRequestDto updateRequest)
    {
        throw new NotImplementedException();
    }

    public Task<DataState<bool>> DeleteEmployeeAsync(long id)
    {
        throw new NotImplementedException();
    }
}