using FluentValidation;

namespace StackOverflowLite.Application.Features.Answers.CreateAnswer;

public class CreateAnswerValidator : AbstractValidator<CreateAnswerCommand>
{
    public CreateAnswerValidator()
    {
        RuleFor(x => x.Content).NotEmpty();
    }
}
