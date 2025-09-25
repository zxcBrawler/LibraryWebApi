using LibraryWebAPI.Data.Dto.Simple;
using LibraryWebAPI.Model;

namespace LibraryWebAPI.Data.Dto.Complex;

public class BookLoanComplexDto : BookLoanSimpleDto
{
    public LibraryBookSimpleDto LibraryBook { get; set; }
   
    public UserSimpleDto User { get; set; }
}