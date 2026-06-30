namespace StackOverflowLite.Domain.Entities;

public class Answer
{
    public Guid Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public Guid QuestionId { get; set; }
    public Guid AuthorId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public Question Question { get; set; } = null!;
    public User Author { get; set; } = null!;
}
