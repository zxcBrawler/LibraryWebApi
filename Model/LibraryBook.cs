using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryWebAPI.Model;


[Table("LibraryBook")]
[Serializable]
public class LibraryBook
{
    [Column("LibraryId")]
    public long LibraryId { get; init; }
    [Column("BookId")]
    public long BookId { get; init; }
    [Column("Quantity")]
    [DefaultValue(0)]
    public long Quantity { get; init; }
    
    public Library? Library { get; init; }
    public Book? Book { get; init; }
}