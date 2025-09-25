using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryWebAPI.Model;


[Table("LibraryBook")]
[Serializable]
public class LibraryBook
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("IdLibraryBook")]
    public long Id { get; set; }
    [Column("LibraryId")]
    public long LibraryId { get; init; }
    [Column("BookId")]
    public long BookId { get; init; }
    [Column("Quantity")]
    [DefaultValue(0)]
    public long Quantity { get; set; }
    
    public Library? Library { get; init; }
    public Book? Book { get; init; }
    public List<BookLoan> BookLoans { get; set; } = [];
}