using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore;

namespace LibraryWebAPI.Model;

[Table("Employee")]
[Serializable]
public class Employee
{
    
    [Key]
    [ForeignKey("User")] 
    public long UserId { get; init; }

    [Required]
    [MaxLength(500)]
    [Column("PasswordHash")]
    public required string PasswordHash { get; init; }
    
    [Required]
    [MaxLength(500)]
    [Column("EmployeeNumber")]
    public required string EmployeeNumber  {get; init; }
    
    [Required]
    [MaxLength(50)]
    [Column("DateOfBirth")]
    public DateOnly DateOfBirth { get; set; }
    
    [Column("LastLoginDateTime")]
    public DateTime? LastLoginDateTime { get; set; } = DateTime.UtcNow;
    

    public User? User { get; set; }
    
    [Column("LibraryId")]
    public long LibraryId { get; init; }
    /// <summary>
    /// 
    /// </summary>
    public Library? Library { get; init; }
}