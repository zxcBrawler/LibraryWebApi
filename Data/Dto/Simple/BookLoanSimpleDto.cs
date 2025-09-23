using System.ComponentModel.DataAnnotations.Schema;
using LibraryWebAPI.Model;

namespace LibraryWebAPI.Data.Dto.Simple;

public class BookLoanSimpleDto
{
    public long Id { get; init; }
    
    public DateOnly FromDate { get; set; }

    public DateOnly DueDate { get; set; }
  
    public DateOnly? ReturnDate { get; set; }
  
    public BookLoanStatusSimpleDto CurrentStatus { get; set; }
   
    public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
}