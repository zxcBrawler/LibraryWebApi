using LibraryWebAPI.Data;
using LibraryWebAPI.Data.Dto.Request;
using LibraryWebAPI.Data.Dto.Simple;

namespace LibraryWebAPI.Domain.Service;

public interface IUserService
{
    Task<DataState<List<UserSimpleDto>>> GetAllUsersAsync();
    Task<DataState<UserSimpleDto>> GetUserByIdAsync(long id);
    Task<DataState<UserSimpleDto>> CreateUserAsync(AddUserRequestDto requestDto);
    Task<DataState<bool>> UpdateUserAsync(long id, AddUserRequestDto updateRequest);
    Task<DataState<bool>> DeleteUserAsync(long id);
}