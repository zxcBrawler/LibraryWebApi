using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryWebAPI.Model;

[Table("Image")]
[Serializable]
public class Image
{
    [Key]
    [Column("IdImage")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }
    
    [Required]
    [MaxLength(200)]
    [Column("FileName")]
    public required string FileName { get; set; }
    
    [Required]
    [Column("ImageData")]
    public byte[] ImageData { get; set; } = [];
    
    [Required]
    [MaxLength(50)]
    [Column("MimeType")]
    public string MimeType { get; set; } = string.Empty;
    
    [Column("FileSize")]
    public long FileSize { get; set; }
    
    [Column("UploadDate")]
    public DateTime UploadDate  { get; set; } = DateTime.UtcNow;
    
    [Column("BookId")]
    public long BookId { get; set; }
    
    public Book? Book { get; set; }
}