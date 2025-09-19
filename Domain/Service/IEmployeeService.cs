using LibraryWebAPI.Data;
using LibraryWebAPI.Data.Dto.Request;
using LibraryWebAPI.Data.Dto.Simple;

namespace LibraryWebAPI.Domain.Service;

public interface IEmployeeService
{
    Task<DataState<List<EmployeeSimpleDto>>> GetAllEmployeesAsync();
    Task<DataState<EmployeeSimpleDto>> GetEmployeeByIdAsync(long id);
    Task<DataState<EmployeeSimpleDto>> CreateEmployeeAsync(AddEmployeeRequestDto requestDto);
    Task<DataState<bool>> UpdateEmployeeAsync(long id, AddEmployeeRequestDto updateRequest);
    Task<DataState<bool>> DeleteEmployeeAsync(long id);
}