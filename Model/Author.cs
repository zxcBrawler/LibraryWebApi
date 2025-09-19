using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryWebAPI.Model;

[Table("Author")]
public class Author
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("IdAuthor")]
    public long Id { get; init; }
    [Required]
    [MaxLength(50)]
    [Column("FirstName")]
    public required string FirstName { get; set; }
    [Required]
    [MaxLength(100)]
    [Column("LastName")]
    public required string LastName { get; set; }
    [MaxLength(100)]
    [Column("MiddleName")]
    public string? MiddleName { get; set; }
    [Column("BirthDate")]
    public DateTime BirthDate { get; set; }
    
    public List<Book> Books { get; init; } = [];
}