using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ZiGi.CMS.Models;

public class Media
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid Id { get; set; }
   
    [Required]
    public required string Url { get; set; }
    public string? AlternateText { get; set; }
    public bool MarkedForDeletion { get; set; }
    public MediaType MediaType { get; set; }
    public DateTimeOffset UploadedAt { get; set; } = DateTimeOffset.Now;
    public DateTimeOffset? MarkedForDeletionAt { get; set; } = null;
}

public enum MediaType
{
    Image,
    Video,
    Audio
}