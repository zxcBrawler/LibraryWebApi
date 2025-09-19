using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryWebAPI.Model;

[Table("Publisher")]
public class Publisher
{
    [Key]
    [Column("IdPublisher")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }
    [Column("Name")]
    [MaxLength(300)]
    public required string Name { get; set; }
    [Column("Email")]
    [MaxLength(100)]
    public required string Email { get; set; }
    [Phone]
    [Column("Phone")]
    [MaxLength(25)]
    public required string Phone { get; set; }
    [Column("Address")]
    public required string Address { get; set; }
    [Column("City")]
    public required string City { get; set; }
    [Column("WebUrl")]
    public string? WebUrl { get; set; }
    
    public List<Book> Books { get; init; } = [];
    
}