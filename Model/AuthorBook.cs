using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryWebAPI.Model;


[Table("AuthorBook")]
[Serializable]
public class AuthorBook
{
    [Column("BookId")]
    public long BookId { get; set; }
    [Column("AuthorId")]
    public long AuthorId { get; set; }
    
    public Book? Book { get; set; }
    public Author? Author { get; set; }
}