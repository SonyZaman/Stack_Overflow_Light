using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StackOverflowLite.Application.Features.Votes.CastVote;
using System.Security.Claims;

namespace StackOverflowLite.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class VotesController : ControllerBase
{
    private readonly IMediator _mediator;
    public VotesController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    public async Task<IActionResult> CastVote(CastVoteCommand command)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        await _mediator.Send(command with { UserId = userId });
        return NoContent();
    }
}
