using System.ComponentModel.DataAnnotations;
using ZiGi.CMS.Models.Content;

namespace ZiGi.CMS.Models;

public class Category
{
    [Key]
    public Guid Id { get; set; }
    
    [Required]
    public required string Url { get; set; } = null!;

    public virtual Category? Parent { get; set; } = null;

    public virtual IList<Category> SubCategories { get; } = [];
    public virtual IList<Post> Posts { get; } = [];
    public virtual IList<Translation> Translations { get; } = [];
}