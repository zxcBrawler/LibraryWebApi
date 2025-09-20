namespace LibraryWebAPI.Data.Dto.Request;

public class AddBookRequestDto
{
    public required string Title { get; set; }

    public required string BookDescription { get; set; }

    public int PageCount { get; set; }

    public double UnitPrice { get; set; }
 
    public DateTime PublishDate { get; set; }
    
    public List<long> GenresId { get; set; } = [];
    
    public List<long> LibrariesId { get; set; } = [];
    
    public List<long> AuthorsId { get; set; } = [];
    
    public List<long> ImagesId { get; set; } = [];
    
    public List<long> PublishersId { get; set; } = [];
}