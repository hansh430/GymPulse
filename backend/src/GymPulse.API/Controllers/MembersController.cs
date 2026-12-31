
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
       
            var member = await _memberService.CreateAsync(request, cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { id = member.Id },
                member);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<MemberResponse>> GetById(Guid id,CancellationToken cancellationToken)
    {
        var member = await _memberService.GetByIdAsync(
            id,
            cancellationToken);

        if (member is null)
        {
            throw new MemberNotFoundException(id);
        }

        return Ok(member);
    }


    [HttpGet]
    public async Task<ActionResult<PagedResponse<MemberResponse>>> GetAll([FromQuery] MemberQueryParameters parameters,  CancellationToken cancellationToken)
    {
            var members = await _memberService.GetPagedAsync(
                parameters,
                cancellationToken);

            return Ok(members);
    }



    [HttpPut("{id:guid}")]
    public async Task<ActionResult<MemberResponse>> Update(Guid id, [FromBody] UpdateMemberRequest request, CancellationToken cancellationToken)
    {
            var member = await _memberService.UpdateAsync(
                id,
                request,
                cancellationToken);

            return Ok(member);
    }


    [HttpPatch("{id:guid}/deactivate")]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken cancellationToken)
    {
            await _memberService.DeactivateAsync(
                id,
                cancellationToken);

        return NoContent();
    }


    [HttpPatch("{id:guid}/activate")]
    public async Task<IActionResult> Activate(Guid id, CancellationToken cancellationToken)
    {
            await _memberService.ActivateAsync(
                id,
                cancellationToken);

            return NoContent();
    }

}
