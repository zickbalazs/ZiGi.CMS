using System.ComponentModel.DataAnnotations;

namespace ZiGi.CMS.Models.Content;

/// <summary>
/// A Block represents an item that must be visualized on the front-end of the system.
/// Blocks generally have a type that is required, a post they are attached to, and ideally content
/// which have been translated for displaying purposes.
/// </summary>
public class Block
{
    [Key]
    public Guid Id { get; set; }
    public BlockType BlockType { get; set; }
    public ushort Index { get; set; }
    public virtual BlockContent Content { get; set; } = null!;
}