using System.ComponentModel.DataAnnotations;
using ZiGi.CMS.Models.Content;

namespace ZiGi.CMS.Models.PostObjects;

public class Summary
{
    [Key]
    public Guid Id { get; set; }
    public virtual IList<Translation> Translations { get; } = [];
}