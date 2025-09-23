using LibraryWebAPI.Data.Dto.Simple;

namespace LibraryWebAPI.Data.Dto.Complex;

public class BookLoanComplexDto : BookLoanSimpleDto
{
    public BookSimpleDto Book { get; set; }
   
    public UserSimpleDto User { get; set; }
}