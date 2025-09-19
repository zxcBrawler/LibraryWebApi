using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryWebAPI.Model;

[Table("BookLoanStatus")]
public class BookLoanStatus
{
    [Key]
    [Column("IdBookLoanStatus")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }
    [Required]
    [MaxLength(100)]
    [Column("StatusName")]
    public string StatusName { get; set; } = string.Empty;
    [Required]
    [MaxLength(100)]
    [Column("DisplayName")]
    public string DisplayName { get; set; } = string.Empty;
    
    public List<BookLoan> BookLoans { get; init; } = [];
}