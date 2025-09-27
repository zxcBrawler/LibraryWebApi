namespace LibraryWebAPI.Data.Dto.Simple;

public class LibraryBookSimpleDto
{
    public long Id { get; set; }
    public LibrarySimpleDto? Library { get; set; }
    public BookSimpleDto? Book { get; set; }
    public long Quantity { get; set; }
}