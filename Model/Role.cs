using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using LibraryWebAPI.Model.Enum;

namespace LibraryWebAPI.Model;

[Table("Role")]
[Serializable]
public class Role
{
    /// <summary>
    /// 
    /// </summary>
    [Key]
    [Column("IdRole")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }
   
    /// <summary>
    /// 
    /// </summary>
    [MaxLength(50)]
    [Column("RoleName")]
    public string RoleName { get; set; } = string.Empty;
    
    [MaxLength(100)]
    [Column("DisplayName")]
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>
    /// 
    /// </summary>
    public List<User> User { get; set; } = [];
}