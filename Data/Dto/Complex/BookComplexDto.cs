using LibraryWebAPI.Data.Dto.Simple;

namespace LibraryWebAPI.Data.Dto.Complex;

public class BookComplexDto : BookSimpleDto
{
    public List<GenreSimpleDto> Genres { get; set; } = [];
    
    public List<LibrarySimpleDto> Libraries { get; set; } = [];
    
    public List<AuthorSimpleDto> Authors { get; set; } = [];
    
    public List<ImageSimpleDto> Images { get; set; } = [];
    
    public List<PublisherSimpleDto> Publishers { get; set; } = [];
}