using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using LibraryWebAPI.Model.Enum;

namespace LibraryWebAPI.Model;

[Table("Book")]
[Serializable]
public class Book
{
    [Key]
    [Column("IdBook")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; init; }
    
    [Required]
    [MaxLength(250)]
    [Column("Title")]
    public required string Title { get; set; }
    
    [Required]
    [Column("BookDescription")]
    public required string BookDescription { get; set; }
    [Column("PageCount")]
    public int PageCount { get; set; }
    
    [DefaultValue(0)]
    [Column("UnitPrice")]
    public double UnitPrice { get; set; }
    
    [Column("PublishDate")]
    public DateTime PublishDate { get; set; }

    public List<Genre> Genres { get; init; } = [];
    public List<Library> Libraries { get; init; } = [];
    public List<Author> Authors { get; init; } = [];
    public List<Image> Images { get; set; } = [];
    public List<Publisher> Publishers { get; init; } = [];
}