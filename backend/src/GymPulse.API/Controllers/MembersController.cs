
using GymPulse.Application.DTOs;
using GymPulse.Application.Exceptions;
using GymPulse.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using GymPulse.Application.Common;
using System.ComponentModel.DataAnnotations;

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
    public async Task<ActionResult<PagedResponse<MemberResponse>>> GetAll([FromQuery] MemberQueryParameters parameters,  CancellationToken cancellationToken)
    {
        try
        {
            var members = await _memberService.GetPagedAsync(
                parameters,
                cancellationToken);

            return Ok(members);
        }
        catch (ValidationException exception)
        {
            return BadRequest(new
            {
                message = exception.Message
            });
        }
    }



    [HttpPut("{id:guid}")]
    public async Task<ActionResult<MemberResponse>> Update(Guid id, [FromBody] UpdateMemberRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var member = await _memberService.UpdateAsync(
                id,
                request,
                cancellationToken);

            return Ok(member);
        }
        catch (MemberNotFoundException exception)
        {
            return NotFound(new
            {
                message = exception.Message
            });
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


    [HttpPatch("{id:guid}/deactivate")]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            await _memberService.DeactivateAsync(
                id,
                cancellationToken);

            return NoContent();
        }
        catch (MemberNotFoundException exception)
        {
            return NotFound(new
            {
                message = exception.Message
            });
        }
    }


    [HttpPatch("{id:guid}/activate")]
    public async Task<IActionResult> Activate(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            await _memberService.ActivateAsync(
                id,
                cancellationToken);

            return NoContent();
        }
        catch (MemberNotFoundException exception)
        {
            return NotFound(new
            {
                message = exception.Message
            });
        }
    }

}
