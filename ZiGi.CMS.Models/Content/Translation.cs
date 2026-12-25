using System.ComponentModel.DataAnnotations;

namespace ZiGi.CMS.Models.Content;

/// <summary>
/// Translations are a core part of the CMS system, every displayed content can and must be translated for at least one
/// language.
/// </summary>
public class Translation
{
    [Key]
    public Guid Id { get; set; }
    public required string Content { get; set; }
    public virtual Language Language { get; set; } = null!;
    public virtual BlockContent Block { get; set; } = null!;
}