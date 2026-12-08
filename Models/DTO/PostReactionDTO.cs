namespace Tabloid.Models.DTO;

public class PostReactionDTO
{
    public int Id                       { get; set; }
    public int PostId                   { get; set; }
    public int UserProfileID            { get; set; }
    public int ReactionTypeId           { get; set; }

    public ReactionTypeDTO ReactionType { get; set; }
}