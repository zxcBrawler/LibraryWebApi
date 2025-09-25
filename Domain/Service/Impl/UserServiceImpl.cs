using AutoMapper;
using LibraryWebAPI.Data;
using LibraryWebAPI.Data.Dto.Request;
using LibraryWebAPI.Data.Dto.Simple;
using LibraryWebAPI.Domain.Repository;
using LibraryWebAPI.Model;
using LibraryWebAPI.Utils;

namespace LibraryWebAPI.Domain.Service.Impl;

public class UserServiceImpl(
    UserRepository userRepository,
    RoleRepository roleRepository,
    IMapper mapper
    ) : IUserService
{
    public async Task<DataState<List<UserSimpleDto>>> GetAllUsersAsync()
    {
        try
        {
            var list = await userRepository.GetAllAsync();
            return DataState<List<UserSimpleDto>>.Success(mapper.Map<List<UserSimpleDto>>(list), StatusCodes.Status200OK);
        }
        catch (Exception e)
        {
            return DataState<List<UserSimpleDto>>.Failure(e.Message, StatusCodes.Status500InternalServerError);
        }
    }

    public async Task<DataState<UserSimpleDto>> GetUserByIdAsync(long id)
    {
        try
        {
            var user = await userRepository.GetByIdAsync(id);
            return user is null ? DataState<UserSimpleDto>.Failure("User Not Found", StatusCodes.Status404NotFound) 
                : DataState<UserSimpleDto>.Success(mapper.Map<UserSimpleDto>(user), StatusCodes.Status200OK);
        }
        catch (Exception e)
        {
            return DataState<UserSimpleDto>.Failure(e.Message, StatusCodes.Status500InternalServerError);
        }
    }

    public async Task<DataState<UserSimpleDto>> CreateUserAsync(AddUserRequestDto requestDto)
    {
        try
        {
            var clientRole = await roleRepository.GetByIdAsync(3);
            var user = await userRepository.FindByPhoneNumberAsync(requestDto.PhoneNumber);
            if (user is not null)
            {
                return DataState<UserSimpleDto>.Failure("User Already Exists", StatusCodes.Status400BadRequest);
            }

            var newUser = new User
            {
                FirstName = requestDto.FirstName,
                LastName = requestDto.LastName,
                PhoneNumber = requestDto.PhoneNumber,
                PasswordHash = PasswordHasher.HashPassword(requestDto.Password),
                Email = requestDto.Email,
                RoleId = 3,
                Role = clientRole
            };
            await userRepository.CreateAsync(newUser);
            return DataState<UserSimpleDto>.Success(mapper.Map<UserSimpleDto>(newUser), StatusCodes.Status200OK);
        }
        catch (Exception e)
        {
            return DataState<UserSimpleDto>.Failure(e.Message, StatusCodes.Status500InternalServerError);
        }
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