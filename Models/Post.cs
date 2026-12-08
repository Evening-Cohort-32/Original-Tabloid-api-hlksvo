using System.ComponentModel.DataAnnotations;

namespace Tabloid.Models;

public class Post
{
    public int Id                               { get; set; }
    public int UserProfileId                    { get; set; }
    public int? CategoryId                      { get; set; }

    public string HeaderImage                   { get; set; }
    [Required]
    public string Title                         { get; set; }
    [Required]
    public string Content                       { get; set; }

    public DateTime CreateDateTime              { get; set; }
    public DateTime? PublishDateTime            { get; set; }

    public bool IsPublished                     { get; set; }
    public bool IsApproved                      { get; set; }

    public UserProfile UserProfile              { get; set; }

    public Category Category                    { get; set; }

    public List<Comment> Comments               { get; set; } = new();

    public List<PostReaction> PostReactions     { get; set; } = new();

    public List<PostTag> PostTags               { get; set; } = new();

}
