
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Tabloid.Models;

public class Comment
{

    public int Id { get; set; }
    public int PostId { get; set; }
    public int UserProfileId { get; set; }

    [Required]
    public string Subject { get; set; }
    [Required]
    public string Content { get; set; }

    public DateTime CreatedDateTime { get; set; }

    //navigation properties

    public Post Post { get; set; }
    public UserProfile UserProfile { get; set; }


}