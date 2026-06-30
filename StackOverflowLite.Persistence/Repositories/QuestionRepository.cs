using Microsoft.EntityFrameworkCore;
using StackOverflowLite.Application.Interfaces.Repositories;
using StackOverflowLite.Domain.Entities;

namespace StackOverflowLite.Persistence.Repositories;

public class QuestionRepository : IQuestionRepository
{
    private readonly AppDbContext _context;

    public QuestionRepository(AppDbContext context)
    {
        _context = context;
    }

    public void Add(Question question) => _context.Questions.Add(question);

    public void Delete(Question question) => _context.Questions.Remove(question);

    public async Task<List<Question>> GetAllAsync(int page, int pageSize, string? tag, CancellationToken cancellationToken = default)
    {
        var query = _context.Questions.Include(q => q.Tags).Include(q => q.Author).AsQueryable();

        if (!string.IsNullOrWhiteSpace(tag))
        {
            query = query.Where(q => q.Tags.Any(t => t.Name.ToLower() == tag.ToLower()));
        }

        return await query
            .OrderByDescending(q => q.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<Question?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Questions
            .Include(q => q.Tags)
            .Include(q => q.Author)
            .FirstOrDefaultAsync(q => q.Id == id, cancellationToken);
    }

    public async Task<Question?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Questions
            .Include(q => q.Tags)
            .Include(q => q.Author)
            .Include(q => q.Answers)
                .ThenInclude(a => a.Author)
            .FirstOrDefaultAsync(q => q.Id == id, cancellationToken);
    }

    public void Update(Question question) => _context.Questions.Update(question);
}
