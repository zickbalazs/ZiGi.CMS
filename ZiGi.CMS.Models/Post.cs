using System.ComponentModel.DataAnnotations;
using ZiGi.CMS.Models.Content;
using ZiGi.CMS.Models.PostObjects;

namespace ZiGi.CMS.Models;

/// <summary>
/// A Post is an object representing an article in the system. 
/// </summary>
public class Post
{
    [Key]
    public Guid Id { get; set; }

    
    
    public DateTimeOffset CreatedAt { get; } = DateTimeOffset.Now;
    public DateTimeOffset? EditedAt { get; set; } = null;
    
    public virtual Thumbnail? Thumbnail { get; set; }
    public virtual Title Title { get; set; } = null!;
    public virtual IList<Block> Blocks { get; } = [];
}