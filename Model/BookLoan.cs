using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryWebAPI.Model;

[Table("BookLoan")]
public class BookLoan
{
    [Key]
    [Column("IdBookLoan")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; init; }
    [Column("LibraryBookId")]
    public long LibraryBookId { get; set; }
    [Column("UserId")]
    public long UserId { get; set; }
    
    [Column("FromDate")]
    public DateOnly FromDate { get; set; }
    [Column("DueDate")]
    public DateOnly DueDate { get; set; }
    [Column("ReturnDate")]
    public DateOnly? ReturnDate { get; set; }
    [Column("CurrentStatus")]
    public required BookLoanStatus CurrentStatus { get; set; }
    [Column("LastUpdated")]
    public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    
    public LibraryBook? LibraryBook { get; init; }
    public User? User { get; set; }
}