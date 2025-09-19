namespace LibraryWebAPI.Data.Dto.Response;

public class TokenResponse
{
    public required string Token { get; set; }
    public DateTime ExpiryDate { get; set; }
}