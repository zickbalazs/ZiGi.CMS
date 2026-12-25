using System.ComponentModel.DataAnnotations;

namespace ZiGi.CMS.Models.PostObjects;

public class Thumbnail
{
    [Key]
    public Guid Id { get; set; }
    public ThumbnailFit Fit { get; set; }

    public virtual Media Media { get; set; } = null!;
}

public enum ThumbnailFit
{
    Fit,
    Cover
}