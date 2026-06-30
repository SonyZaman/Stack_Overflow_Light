using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StackOverflowLite.Application.Features.Answers.AcceptAnswer;
using StackOverflowLite.Application.Features.Answers.CreateAnswer;
using StackOverflowLite.Application.Features.Answers.DeleteAnswer;
using StackOverflowLite.Application.Features.Answers.UpdateAnswer;
using System.Security.Claims;

namespace StackOverflowLite.API.Controllers;

[ApiController]
[Route("api/questions/{questionId}/answers")]
public class AnswersController : ControllerBase
{
    private readonly IMediator _mediator;
    public AnswersController(IMediator mediator) => _mediator = mediator;

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create(Guid questionId, CreateAnswerCommand command)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (questionId != command.QuestionId) return BadRequest("Question ID mismatch");
        var id = await _mediator.Send(command with { AuthorId = userId });
        return Ok(new { id });
    }

    [Authorize]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid questionId, Guid id, UpdateAnswerCommand command)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (id != command.Id) return BadRequest("ID mismatch");
        await _mediator.Send(command with { UserId = userId });
        return NoContent();
    }

    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid questionId, Guid id)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        await _mediator.Send(new DeleteAnswerCommand(id, userId));
        return NoContent();
    }

    [Authorize]
    [HttpPost("{id}/accept")]
    public async Task<IActionResult> Accept(Guid questionId, Guid id)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        await _mediator.Send(new AcceptAnswerCommand(questionId, id, userId));
        return NoContent();
    }

    [Authorize]
    [HttpPost("unmark-accepted")]
    public async Task<IActionResult> UnmarkAccepted(Guid questionId)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        await _mediator.Send(new AcceptAnswerCommand(questionId, null, userId));
        return NoContent();
    }
}
