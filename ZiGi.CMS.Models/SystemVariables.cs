using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ZiGi.CMS.Models;

public class SystemVariables
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    public SystemVariableType VarType { get; set; } = SystemVariableType.Boolean;
    
    [Required] 
    public required string Name { get; set; } = null!;

    [Required] 
    public required string Description { get; set; } = null!;

    [Required]
    public required string Value { get; set; } = null!;
}

public enum SystemVariableType
{
    Number,
    Boolean,
    String
}