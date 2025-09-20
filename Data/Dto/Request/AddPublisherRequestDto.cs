namespace LibraryWebAPI.Data.Dto.Request;

public class AddPublisherRequestDto
{
    public required string Name { get; set; }
  
    public required string Email { get; set; }
    
    public required string Phone { get; set; }
    
    public required string Address { get; set; }
   
    public required string City { get; set; }

    public string? WebUrl { get; set; }
}