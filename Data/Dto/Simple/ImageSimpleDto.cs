namespace LibraryWebAPI.Data.Dto.Simple;

public class ImageSimpleDto
{
    public long Id { get; init; }
    
    public required string FileName { get; set; }
   
    public byte[] ImageData { get; set; } = [];
  
    public string MimeType { get; set; } = string.Empty;

    public long FileSize { get; set; }
    
    public DateTime UploadDate  { get; set; } = DateTime.UtcNow;
}