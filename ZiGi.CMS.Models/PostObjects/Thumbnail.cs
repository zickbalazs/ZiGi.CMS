using System.ComponentModel.DataAnnotations;

namespace ZiGi.CMS.Models.PostObjects;

public class Thumbnail
{
    [Key]
    public Guid Id { get; set; }
    public ThumbnailFit Fit { get; set; }
    [Required]
    public string MediaUrl { get; set; } = null!;
}

public enum ThumbnailFit
{
    Fit,
    Cover
}