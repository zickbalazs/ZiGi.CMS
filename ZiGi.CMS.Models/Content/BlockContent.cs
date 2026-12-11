using System.ComponentModel.DataAnnotations;

namespace ZiGi.CMS.Models.Content;

public class BlockContent
{
    [Key]
    public Guid Id { get; set; }
    public virtual IList<Translation> Translations { get; } = [];
}