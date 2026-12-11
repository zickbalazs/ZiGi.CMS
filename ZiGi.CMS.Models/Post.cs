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

    public bool IsPublished { get; set; } = false;
    public bool IsIndexed { get; set; } = false;
    
    public virtual Category Category { get; set; } = null!;
    
    public virtual Title Title { get; set; } = null!;
    public virtual Summary Summary { get; set; } = null!;
    public virtual Thumbnail? Thumbnail { get; set; }
    public virtual IList<Block> Blocks { get; } = [];
    public virtual IList<Tag> Tags { get; } = [];
}