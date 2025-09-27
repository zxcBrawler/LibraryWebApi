using LibraryWebAPI.Data.Dto.Simple;

namespace LibraryWebAPI.Data.Dto.Complex;

public class PublisherComplexDto : PublisherSimpleDto
{
    public List<BookSimpleDto> Books { get; set; } = [];
}