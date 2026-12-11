using System.ComponentModel.DataAnnotations;
using ZiGi.CMS.Models.Content;

namespace ZiGi.CMS.Models;

public class CalendarEvent
{
    [Key]
    public Guid Id { get; set; }
    
    [Required]
    public DateTimeOffset Start { get; set; }
    public DateTimeOffset? End { get; set; }
    public bool IsWholeDayEvent { get; set; } = false;
    public string? ReferencePath { get; set; }

    public virtual IList<Translation> Translations { get; } = [];
}