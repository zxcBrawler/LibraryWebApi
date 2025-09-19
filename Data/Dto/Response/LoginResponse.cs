using System.Text.Json.Serialization;

namespace LibraryWebAPI.Data.Dto.Response;

/// <summary>
/// 
/// </summary>
public class LoginResponse
{
    public string AccessToken { get; set; }
    public DateTime AccessTokenExpiryDate { get; set; }
    public string RefreshToken { get; set; }
    public DateTime RefreshTokenExpiryDate { get; set; }
}