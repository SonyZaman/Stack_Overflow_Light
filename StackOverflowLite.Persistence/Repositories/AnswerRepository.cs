using Microsoft.EntityFrameworkCore;
using StackOverflowLite.Application.Interfaces.Repositories;
using StackOverflowLite.Domain.Entities;

namespace StackOverflowLite.Persistence.Repositories;

public class AnswerRepository : IAnswerRepository
{
    private readonly AppDbContext _context;

    public AnswerRepository(AppDbContext context)
    {
        _context = context;
    }

    public void Add(Answer answer) => _context.Answers.Add(answer);

    public void Delete(Answer answer) => _context.Answers.Remove(answer);

    public async Task<Answer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Answers
            .Include(a => a.Author)
            .Include(a => a.Question)
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
    }

    public async Task<List<Answer>> GetByQuestionIdAsync(Guid questionId, CancellationToken cancellationToken = default)
    {
        return await _context.Answers
            .Include(a => a.Author)
            .Where(a => a.QuestionId == questionId)
            .OrderBy(a => a.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public void Update(Answer answer) => _context.Answers.Update(answer);
}
