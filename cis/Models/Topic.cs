namespace cis.Models;

public class Topic
{
    public Guid Id { get; set; }
    public string UserId { get; set; }
    
    public string Title { get; set; }
    public string Description { get; set; }
    
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    
    public ICollection<Idea> Ideas { get; set; }
}