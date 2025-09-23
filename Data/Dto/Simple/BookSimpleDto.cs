namespace LibraryWebAPI.Data.Dto.Simple;

public class BookSimpleDto
{
    public long Id { get; set; }
    public required string Title { get; set; }

    public required string BookDescription { get; set; }

    public int PageCount { get; set; }

    public double UnitPrice { get; set; }
 
    public DateTime PublishDate { get; set; }
}