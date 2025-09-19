using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using LibraryWebAPI.Model.Enum;

namespace LibraryWebAPI.Model;

[Table("Genre")]
[Serializable]
public class Genre
{
    [Key]
    [Column("IdGenre")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; init; }
    [Required]
    [MaxLength(100)]
    [Column("GenreName")]
    public string GenreName { get; set; } = string.Empty;
    [Required]
    [MaxLength(100)]
    [Column("DisplayName")]
    public string DisplayName { get; set; } = string.Empty;
    
    public List<Book> Books { get; init; } = [];
}