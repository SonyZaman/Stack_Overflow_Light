using Microsoft.AspNetCore.Identity;

namespace StackOverflowLite.Domain.Entities;

public class User : IdentityUser<Guid>
{
    public int Reputation { get; set; } = 0;
    
    // Navigation properties
    public ICollection<Question> Questions { get; set; } = new List<Question>();
    public ICollection<Answer> Answers { get; set; } = new List<Answer>();
    public ICollection<Vote> Votes { get; set; } = new List<Vote>();
}
