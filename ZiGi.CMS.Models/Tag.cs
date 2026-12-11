using System.ComponentModel.DataAnnotations;

namespace ZiGi.CMS.Models;

public class Tag
{
    [Key]
    public Guid Id { get; set; }
    
    [Required]
    public required string Name { get; set; }

    public IList<Post> Posts { get; } = [];
}