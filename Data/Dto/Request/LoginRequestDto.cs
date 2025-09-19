namespace LibraryWebAPI.Data.Dto.Request;

/// <summary>
/// 
/// </summary>
public class LoginRequestDto
{
    /// <summary>
    /// 
    /// </summary>
    public required string EmployeeNumber { get; set; }
    /// <summary>
    /// 
    /// </summary>
    public required string Password { get; set; }
}