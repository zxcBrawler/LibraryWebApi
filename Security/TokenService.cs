using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using LibraryWebAPI.Data;
using LibraryWebAPI.Data.Dto.Response;
using LibraryWebAPI.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace LibraryWebAPI.Security;
/// <summary>
/// 
/// </summary>
/// <param name="config"></param>
/// <param name="dbContext"></param>
public class TokenService(IConfiguration config, AppDbContext dbContext) : ITokenService
{
    private string ValidateSigningKey()
    {
        var key = config["Jwt:Key"];
        
        if (string.IsNullOrEmpty(key) || key.Length < 32)
            throw new ApplicationException("Key must be at least 32 characters long");

        return key;
    }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="claims"></param>
    /// <returns></returns>
    public TokenResponse GenerateAccessToken(ICollection<Claim> claims)
    {
        return GenerateJwtToken(
            claims: claims,
            expires: DateTime.UtcNow.AddDays(1),
            signingKey: ValidateSigningKey() 
        );
    }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="claims"></param>
    /// <returns></returns>
    public TokenResponse GenerateRefreshToken(ICollection<Claim> claims)
    {
        return GenerateJwtToken(
            claims: claims,
            expires: DateTime.UtcNow.AddDays(2),
            signingKey: ValidateSigningKey()
        );
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="claims"></param>
    /// <param name="expires"></param>
    /// <param name="signingKey"></param>
    /// <returns></returns>
    private TokenResponse GenerateJwtToken(
        ICollection<Claim> claims,
        DateTime expires,
        string signingKey)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: config["Jwt:Issuer"],
            audience: config["Jwt:Audience"],
            claims: claims,
            expires: expires,
            signingCredentials: credentials
        );

        return new TokenResponse
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            ExpiryDate = expires
        };
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="employee"></param>
    /// <returns></returns>
    public ICollection<Claim> WriteClaims(Employee? employee)
    {
        return
        [
            new Claim(ClaimTypes.NameIdentifier, employee.UserId.ToString()),
            new Claim(ClaimTypes.Name, employee.User.FirstName + " " + employee.User.LastName),
            new Claim(ClaimTypes.Authentication, employee.EmployeeNumber),
            new Claim(ClaimTypes.Role, employee.User.Role.RoleName),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        ];
    }
    
    /// <summary>
    /// 
    /// </summary>
    /// <param name="employeeId"></param>
    /// <param name="token"></param>
    public async Task StoreRefreshTokenAsync(long employeeId, TokenResponse token)
    {
        var existingTokens = await dbContext.RefreshTokens
            .Where(rt => rt.Employee.UserId == employeeId)
            .ToListAsync();

        foreach (var oldToken in existingTokens)
        {
            oldToken.RevokedAt = DateTime.UtcNow;
            oldToken.IsRevoked = true;
        }
        
        var hashedToken = HashToken(token.Token);
        await dbContext.RefreshTokens.AddAsync(new RefreshToken
        {
            EmployeeId = employeeId,
            ExpiryDate = token.ExpiryDate,
            HashedToken = hashedToken
        });
        
        await dbContext.SaveChangesAsync();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="employeeId"></param>
    public async Task RevokeTokensFromUser(long employeeId)
    {
        var tokens = await dbContext.RefreshTokens
            .Where(rt => rt.Employee.UserId == employeeId)
            .ToListAsync();

        foreach (var token in tokens)
        {
            token.IsRevoked = true;
            token.RevokedAt = DateTime.UtcNow;
        }
        await dbContext.SaveChangesAsync();
    }



    /// <summary>
    /// 
    /// </summary>
    /// <param name="expiredAccessToken"></param>
    /// <param name="refreshToken"></param>
    /// <returns></returns>
    /// <exception cref="SecurityTokenException"></exception>
    /// <exception cref="ArgumentException"></exception>
    public async Task<TokenResponse> RefreshTokensAsync(string expiredAccessToken, string refreshToken)
    {
        var principal = GetPrincipalFromExpiredToken(expiredAccessToken);
        if (principal == null)
            throw new SecurityTokenException("Invalid access token");
        
        var employeeId = principal.FindFirstValue(ClaimTypes.NameIdentifier);
        var jti = principal.FindFirstValue(JwtRegisteredClaimNames.Jti);
    
        if (string.IsNullOrEmpty(employeeId) || string.IsNullOrEmpty(jti))
            throw new SecurityTokenException("Missing required claims");
        
        /*var isValidRefresh = await ValidateRefreshTokenAsync(int.Parse(employeeId), refreshToken);
        if (!isValidRefresh)
            throw new SecurityTokenException("Invalid refresh token");*/
        
        var user = await dbContext.Employees
            .Include(u => u.User.Role)
            .FirstOrDefaultAsync(u => u.UserId == int.Parse(employeeId));
    
        if (user == null)
            throw new ArgumentException("User not found");
        
        var claims = WriteClaims(user);
        var newAccessToken = GenerateAccessToken(claims);
        return newAccessToken;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="refreshToken"></param>
    /// <returns></returns>
    /// <exception cref="SecurityTokenException"></exception>
    /// <exception cref="ArgumentException"></exception>
    public async Task<LoginResponse> UpdateAllTokens(string accessToken, string refreshToken)
    {
        var principal = GetPrincipalFromExpiredToken(accessToken);
        if (principal == null)
            throw new SecurityTokenException("Invalid access token");
        
        var employeeId = principal.FindFirstValue(ClaimTypes.NameIdentifier);
        var jti = principal.FindFirstValue(JwtRegisteredClaimNames.Jti);
    
        if (string.IsNullOrEmpty(employeeId) || string.IsNullOrEmpty(jti))
            throw new SecurityTokenException("Missing required claims");
        
        var user = await dbContext.Employees
            .Include(u => u.User.Role)
            .FirstOrDefaultAsync(u => u.UserId == int.Parse(employeeId));
    
        if (user == null)
            throw new ArgumentException("User not found");
        
        var claims = WriteClaims(user);
        var newAccessToken = GenerateAccessToken(claims);
        var newRefreshToken = GenerateRefreshToken(claims);
        await StoreRefreshTokenAsync(long.Parse(employeeId), newRefreshToken);
        return new LoginResponse()
        {
            AccessToken = newAccessToken.Token,
            AccessTokenExpiryDate = newAccessToken.ExpiryDate,
            RefreshToken = newRefreshToken.Token,
            RefreshTokenExpiryDate = newRefreshToken.ExpiryDate,
        };
    }

    private static string HashToken(string token)
    {
        return Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
    }
    private ClaimsPrincipal? GetPrincipalFromExpiredToken(string token)
    {
        var tokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(ValidateSigningKey())),
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = false
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        try
        {
            return tokenHandler.ValidateToken(token, tokenValidationParameters, out _);
        }
        catch
        {
            return null;
        }
    }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="employeeId"></param>
    /// <param name="refreshToken"></param>
    /// <returns></returns>
    private async Task<bool> ValidateRefreshTokenAsync(int employeeId, string refreshToken)
    {
        var hashedToken = HashToken(refreshToken);
    
        return await dbContext.RefreshTokens
            .AnyAsync(rt => 
                rt.EmployeeId == employeeId &&
                rt.HashedToken == hashedToken &&
                !rt.IsRevoked &&
                rt.ExpiryDate > DateTime.UtcNow);
    }
}