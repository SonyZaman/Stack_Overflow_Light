using StackOverflowLite.Domain.Enums;

namespace StackOverflowLite.Domain.Entities;

public class Vote
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public VotableType VotableType { get; set; }
    public Guid VotableId { get; set; }
    public VoteValue Value { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation properties
    public User User { get; set; } = null!;
}
