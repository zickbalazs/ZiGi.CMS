using System.ComponentModel.DataAnnotations;

namespace ZiGi.CMS.Models.Content;

/// <summary>
/// Languages are used for translating Block, or any content that is displayed in the system.
/// </summary>
public class Language
{
    [Key]
    public int Id { get; set; }
    [MaxLength(3)]
    public required string HtmlLangCode { get; set; }
    [MaxLength(5)]
    public required string Abbreviation { get; set; }
    [MaxLength(64)]
    public string? Name { get; set; }
    [MaxLength(64)]
    public string? FlagName { get; set; }

    public virtual IList<Translation> Translations { get; } = [];
}