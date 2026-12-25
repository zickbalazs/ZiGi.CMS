using System.ComponentModel.DataAnnotations;

namespace ZiGi.CMS.Models.PostObjects;

public class Thumbnail
{
    [Key]
    public Guid Id { get; set; }
    public ThumbnailFit Fit { get; set; }
    [Required]
    public string MediaUrl { get; set; } = null!;

    public string? AlternateText { get; set; } = null;

    public bool IsMarkedForDeletion { get; set; } = false;
}

public enum ThumbnailFit
{
    Fit,
    Cover
}