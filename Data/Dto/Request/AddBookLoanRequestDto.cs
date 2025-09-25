namespace LibraryWebAPI.Data.Dto.Request;

public class AddBookLoanRequestDto
{
    public long LibraryBookId { get; set; }
    public long UserId { get; set; }
    public int DaysCount { get; set; }
}