using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryWebAPI.Model;

[Table("User")]
[Serializable]
public class User
{
    [Key]
    [Column("IdUser")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; init; }
    
    [Required]
    [MaxLength(100)]
    [Column("FirstName")]
    public required string FirstName { get; set; }
   
    [MaxLength(100)]
    [Column("LastName")]
    public string? LastName { get; set; }
    
    [Phone]
    [Required]
    [MaxLength(25)]
    [Column("PhoneNumber")]
    public required string PhoneNumber { get; set; }
    
    [EmailAddress]
    [MaxLength(250)]
    [Column("Email")]
    public string? Email { get; set; }
    
    [Required]
    [MaxLength(500)]
    [Column("PasswordHash")]
    public required string PasswordHash { get; init; }
    
    [Column("LastLoginDateTime")]
    public DateTime? LastLoginDateTime { get; set; } = DateTime.UtcNow;
    
    [Column("RoleId")]
    public long RoleId { get; set; }
    
    public Role? Role { get; set; }
    
    public Employee? Employee { get; set; }
}