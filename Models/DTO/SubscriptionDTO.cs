namespace Tabloid.Models.DTO;

public class SubscriptionDTO
{
    public int Id                   { get; set; }
    public int SubscriberId         { get; set; }
    public int AuthorId             { get; set; }

    public DateTime BeginDateTime   { get; set; }

    public DateTime? EndDateTime    { get; set; }
}