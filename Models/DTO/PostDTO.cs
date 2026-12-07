namespace Tabloid.Models.DTO;

public class PostDTO
{
    public int Id                               { get; set; }
    public int UserProfileId                    { get; set; }
    public int? CategoryId                      { get; set; }

    public string HeaderImage                   { get; set; }
    public string Title                         { get; set; }
    public string Content                       { get; set; }

    public DateTime CreateDateTime              { get; set; }
    public DateTime? PublishDateTime            { get; set; }

    public bool IsPublished                     { get; set; }
    public bool IsApproved                      { get; set; }

    public UserProfile UserProfile              { get; set; }
    public CategoryDTO Category                 { get; set; }

    public List<CommentDTO> Comments            { get; set; }
    public List<PostReactionDTO> PostReactions  { get; set; }
    public List<PostTagDTO> PostTags            { get; set; }
}