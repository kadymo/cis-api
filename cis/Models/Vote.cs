using cis.Models.Enums;

namespace cis.Models;

public class Vote
{
    public Guid Id { get; set; }
    public string IdeaId { get; set; }
    public string UserId { get; set; }
    
    public string Title { get; set; }
    public string Description { get; set; }
    public VoteType Type { get; set; }
    
    public DateTime VotedAt { get; set; }
    
    public Idea Idea { get; set; }
}