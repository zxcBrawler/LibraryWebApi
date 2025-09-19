using LibraryWebAPI.Data;
using LibraryWebAPI.Data.Dto.Request;
using LibraryWebAPI.Data.Dto.Response;
using LibraryWebAPI.Domain.Repository;
using LibraryWebAPI.Model;
using LibraryWebAPI.Security;
using LibraryWebAPI.Utils;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace LibraryWebAPI.Domain.Service.Impl
{
    /// <summary>
    /// The authorization service class
    /// </summary>
    public class AuthorizationServiceImpl(EmployeeRepository repository, ITokenService tokenService) : IAuthorizationService
    {
        
       /// <summary>
       /// 
       /// </summary>
       /// <param name="loginRequestDto"></param>
       /// <returns></returns>
       public async Task<DataState<LoginResponse>> LoginAsync(LoginRequestDto loginRequestDto)
       {
           var employee = await repository.GetEmployeeByNumber(loginRequestDto.EmployeeNumber);
           if (employee == null)
               return DataState<LoginResponse>.Failure("User not found", StatusCodes.Status404NotFound);
           
           var result =  PasswordHasher.VerifyPassword(loginRequestDto.Password, employee.PasswordHash);
           
           if (!result) return DataState<LoginResponse>.Failure("Invalid credentials", StatusCodes.Status400BadRequest);
           
           var claims = tokenService.WriteClaims(employee);
           var accessToken = tokenService.GenerateAccessToken(claims);
           var refreshToken = tokenService.GenerateRefreshToken(claims);

           await tokenService.StoreRefreshTokenAsync(employee.UserId, refreshToken);
           return DataState<LoginResponse>.Success(new LoginResponse
           {
               AccessToken = accessToken.Token, 
               RefreshToken = refreshToken.Token,
               AccessTokenExpiryDate = accessToken.ExpiryDate,
               RefreshTokenExpiryDate = refreshToken.ExpiryDate
           }, StatusCodes.Status200OK);
       }

       /// <summary>
       /// 
       /// </summary>
       /// <param name="userId"></param>
       /// <param name="jti"></param>
       /// <returns></returns>
       public async Task<DataState<string>> LogoutAsync(long userId, string jti)
       {
           await tokenService.RevokeTokensFromUser(userId);
           return DataState<string>.Success("Logout successful", StatusCodes.Status200OK);
       }

       /// <summary>
       /// 
       /// </summary>
       /// <param name="refreshTokenRequestDto"></param>
       /// <returns></returns>
       public async Task<DataState<TokenResponse>> RefreshToken(RefreshTokenRequestDto refreshTokenRequestDto)
       {
           try
           {
               var newTokens = await tokenService.RefreshTokensAsync(
                   refreshTokenRequestDto.OldAccessToken, 
                   refreshTokenRequestDto.RefreshToken);
        
               return DataState<TokenResponse>.Success(newTokens, StatusCodes.Status200OK);
           }
           catch (SecurityTokenException ex)
           {
               return DataState<TokenResponse>.Failure(ex.Message, StatusCodes.Status401Unauthorized);
           }
           catch (ArgumentException ex)
           {
               return DataState<TokenResponse>.Failure(ex.Message, StatusCodes.Status400BadRequest);
           }
           catch (Exception ex)
           {
               return DataState<TokenResponse>.Failure(ex.Message, StatusCodes.Status500InternalServerError);
           }
          
       }
    }
}
