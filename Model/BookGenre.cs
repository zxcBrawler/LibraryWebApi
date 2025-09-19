using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryWebAPI.Model;


[Table("BookGenre")]
[Serializable]
public class BookGenre
{
    [Column("BookId")]
    public long BookId { get; set; }
    [Column("GenreId")]
    public long GenreId { get; set; }
    
    public Book? Book { get; set; }
    public Genre? Genre { get; set; }
}