namespace LibraryWebAPI.Data.Dto.Simple;

public class PublisherSimpleDto
{
    public long Id { get; set; }
    public required string Name { get; set; }
  
    public required string Email { get; set; }
    
    public required string Phone { get; set; }
    
    public required string Address { get; set; }
   
    public required string City { get; set; }

    public string? WebUrl { get; set; }
}