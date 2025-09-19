namespace LibraryWebAPI.Data.Dto.Simple;

public class RoleSimpleDto
{
    public long Id { get; set; }
    public string RoleName { get; set; } = string.Empty;
    
    public string DisplayName { get; set; } = string.Empty;
}