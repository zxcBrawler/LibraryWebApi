using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryWebAPI.Model;

[Table("RefreshToken")]
[Serializable]
public class RefreshToken
{
    
    /// <summary>
    /// 
    /// </summary>
    [Key]
    [Column("IdToken")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; init; }
    /// <summary>
    /// 
    /// </summary>
    [Column("HashedToken")]
    public required string HashedToken { get; set; }
    
    /// <summary>
    /// 
    /// </summary>
    [Column("ExpiryDate")]
    public DateTime ExpiryDate { get; init; }
    
    /// <summary>
    /// 
    /// </summary>
    [Column("IsRevoked")]
    [DefaultValue(false)]
    public bool IsRevoked { get; set; }
    
    /// <summary>
    /// 
    /// </summary>
    [Column("RevokedAt")]
    public DateTime? RevokedAt { get; set; }
    /// <summary>
    /// 
    /// </summary>
    [Column("EmployeeId")]
    public long EmployeeId { get; init; }
    
    /// <summary>
    /// 
    /// </summary>
    public Employee? Employee { get; set; }
}