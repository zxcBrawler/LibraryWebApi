using LibraryWebAPI.Data;
using LibraryWebAPI.Data.Dto.Request;
using LibraryWebAPI.Data.Dto.Response;

namespace LibraryWebAPI.Domain.Service;

public interface IAuthorizationService
{
    Task<DataState<LoginResponse>> LoginAsync(LoginRequestDto loginRequestDto);
    Task<DataState<string>> LogoutAsync(long userId, string jti);
    Task<DataState<TokenResponse>> RefreshToken(RefreshTokenRequestDto refreshTokenRequestDto);
}