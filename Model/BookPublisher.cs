using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryWebAPI.Model;

[Table("BookPublisher")]
public class BookPublisher
{
    [Column("BookId")]
    public long BookId { get; set; }
    [Column("PublisherId")]
    public long PublisherId { get; set; }
    [Column("PublicationYear")]
    public int PublicationYear { get; set; }
    public Book? Book { get; set; }
    public Publisher? Publisher { get; set; }
}