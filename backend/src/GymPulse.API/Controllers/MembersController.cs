
using GymPulse.Application.DTOs;
using GymPulse.Application.Exceptions;
using GymPulse.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymPulse.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MembersController : ControllerBase
{
    private readonly IMemberService _memberService;

    public MembersController(IMemberService memberService)
    {
        _memberService = memberService;
    }

    [HttpPost]
    public async Task<ActionResult<MemberResponse>> Create([FromBody] CreateMemberRequest request,CancellationToken cancellationToken)
    {
        try
        {
            var member = await _memberService.CreateAsync(request, cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { id = member.Id },
                member);
        }
        catch (DuplicateMemberException exception)
        {
            return Conflict(new
            {
                message = exception.Message
            });
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new
            {
                message = exception.Message
            });
        }
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<MemberResponse>> GetById(Guid id,CancellationToken cancellationToken)
    {
        var member = await _memberService.GetByIdAsync(
            id,
            cancellationToken);

        if (member is null)
        {
            return NotFound(new
            {
                message = "Member not found."
            });
        }

        return Ok(member);
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<MemberResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var members = await _memberService.GetAllAsync(
            cancellationToken);

        return Ok(members);
    }
}
