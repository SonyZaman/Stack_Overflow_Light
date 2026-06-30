namespace StackOverflowLite.Domain.Entities;

public class Question
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Guid AuthorId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int ViewsCount { get; set; }
    
    public Guid? AcceptedAnswerId { get; set; }
    
    // Navigation properties
    public User Author { get; set; } = null!;
    public Answer? AcceptedAnswer { get; set; }
    public ICollection<Answer> Answers { get; set; } = new List<Answer>();
    public ICollection<Tag> Tags { get; set; } = new List<Tag>();
}
