using System.ComponentModel.DataAnnotations;

namespace Tabloid.Models;

public class ReactionType
{
    public int Id                       { get; set; }

    [Required]
    public string ReactionImage         { get; set; }
}