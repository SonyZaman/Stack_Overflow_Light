using MediatR;
using StackOverflowLite.Application.Interfaces.Repositories;
using StackOverflowLite.Domain.Entities;

namespace StackOverflowLite.Application.Features.Questions.CreateQuestion;

public class CreateQuestionHandler : IRequestHandler<CreateQuestionCommand, Guid>
{
    private readonly IQuestionRepository _questionRepository;
    private readonly ITagRepository _tagRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateQuestionHandler(IQuestionRepository questionRepository, ITagRepository tagRepository, IUnitOfWork unitOfWork)
    {
        _questionRepository = questionRepository;
        _tagRepository = tagRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateQuestionCommand request, CancellationToken cancellationToken)
    {
        var question = new Question
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Description = request.Description,
            AuthorId = request.AuthorId,
            CreatedAt = DateTime.UtcNow
        };

        if (request.Tags != null && request.Tags.Any())
        {
            var existingTags = await _tagRepository.GetByNamesAsync(request.Tags, cancellationToken);
            foreach (var tagName in request.Tags)
            {
                var tag = existingTags.FirstOrDefault(t => t.Name.ToLower() == tagName.ToLower());
                if (tag == null)
                {
                    tag = new Tag { Id = Guid.NewGuid(), Name = tagName };
                    _tagRepository.Add(tag);
                }
                question.Tags.Add(tag);
            }
        }

        _questionRepository.Add(question);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return question.Id;
    }
}
