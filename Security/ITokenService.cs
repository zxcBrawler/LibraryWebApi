using System.Security.Claims;
using LibraryWebAPI.Data.Dto.Response;
using LibraryWebAPI.Model;

namespace LibraryWebAPI.Security;

/// <summary>
/// 
/// </summary>
public interface ITokenService
{
     /// <summary>
     /// 
     /// </summary>
     /// <param name="claims"></param>
     /// <returns></returns>
     TokenResponse GenerateAccessToken(ICollection<Claim> claims);
     /// <summary>
     /// 
     /// </summary>
     /// <param name="claims"></param>
     /// <returns></returns>
     TokenResponse GenerateRefreshToken(ICollection<Claim> claims);
     /// <summary>
     /// 
     /// </summary>
     /// <param name="employee"></param>
     /// <returns></returns>
     ICollection<Claim> WriteClaims(Employee? employee);
     /// <summary>
     /// 
     /// </summary>
     /// <param name="employeeId"></param>
     /// <param name="token"></param>
     /// <returns></returns>
     Task StoreRefreshTokenAsync(long employeeId, TokenResponse token);
     /// <summary>
     /// 
     /// </summary>
     /// <param name="employeeId"></param>
     /// <returns></returns>
     Task RevokeTokensFromUser(long employeeId);

     /// <summary>
     /// 
     /// </summary>
     /// <param name="expiredAccessToken"></param>
     /// <param name="refreshToken"></param>
     /// <returns></returns>
     Task<TokenResponse> RefreshTokensAsync(string expiredAccessToken, string refreshToken);
     /// <summary>
     /// 
     /// </summary>
     /// <param name="accessToken"></param>
     /// <param name="refreshToken"></param>
     /// <returns></returns>
     Task<LoginResponse> UpdateAllTokens(string accessToken, string refreshToken);
}