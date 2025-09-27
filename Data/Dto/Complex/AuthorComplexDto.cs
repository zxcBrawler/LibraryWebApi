using LibraryWebAPI.Data.Dto.Simple;

namespace LibraryWebAPI.Data.Dto.Complex;

public class AuthorComplexDto : AuthorSimpleDto
{
    public List<BookSimpleDto> Books { get; set; } = [];
}