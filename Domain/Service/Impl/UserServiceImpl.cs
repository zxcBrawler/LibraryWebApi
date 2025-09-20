using LibraryWebAPI.Data;
using LibraryWebAPI.Data.Dto.Request;
using LibraryWebAPI.Data.Dto.Simple;
using LibraryWebAPI.Domain.Repository;

namespace LibraryWebAPI.Domain.Service.Impl;

public class UserServiceImpl(
    UserRepository userRepository
    ) : IUserService
{
    public Task<DataState<List<UserSimpleDto>>> GetAllUsersAsync()
    {
        throw new NotImplementedException();
    }

    public Task<DataState<UserSimpleDto>> GetUserByIdAsync(long id)
    {
        throw new NotImplementedException();
    }

    public Task<DataState<UserSimpleDto>> CreateUserAsync(AddUserRequestDto requestDto)
    {
        throw new NotImplementedException();
    }

    public Task<DataState<bool>> UpdateUserAsync(long id, AddUserRequestDto updateRequest)
    {
        throw new NotImplementedException();
    }

    public Task<DataState<bool>> DeleteUserAsync(long id)
    {
        throw new NotImplementedException();
    }
}