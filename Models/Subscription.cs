namespace Tabloid.Models;

public class Subscription
{
    public int Id { get; set; }
    public int SubscriberId { get; set; }
    public int AuthorId { get; set; }

    public DateTime BeginDateTime { get; set; }
    public DateTime? EndDateTime { get; set; }

    //navigation properties

    public UserProfile Subscriber { get; set; }

    public UserProfile Author { get; set; }
}