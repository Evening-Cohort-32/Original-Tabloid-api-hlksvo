using System.ComponentModel.DataAnnotations.Schema;

namespace Tabloid.Models;

public class PostReaction
{
    public int Id { get; set; }
    public int PostId { get; set; }
    public int UserProfileId { get; set; }
    public int ReactionTypeId { get; set; }

    [ForeignKey("ReactionTypeId")]
    public ReactionType ReactionType { get; set; }
    public Post Post { get; set; }
    public UserProfile UserProfile { get; set; }

}