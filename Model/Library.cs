using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace LibraryWebAPI.Model;

[Table("Library")]
[Serializable]
public class Library
{
    
    [Key]
    [Column("IdLibrary")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; init; }
    
    [Column("Address")]
    [MaxLength(250)]
    [Required]
    public string? Address { get; set; }
    
    [Column("Name")]
    [MaxLength(250)]
    [Required]
    public string? Name { get; set; }

    public List<Employee> Employees { get; init; } = [];
    public List<Book> Books { get; init; } = [];

}