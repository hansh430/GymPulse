using GymPulse.Application.DTOs;
using GymPulse.Application.Interfaces;
using GymPulse.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace GymPulse.API.Controllers;

[ApiController]
[Route("api/memberships")]
public class MembershipsController : ControllerBase
{
    private readonly IMembershipService _membershipService;

    public MembershipsController(
        IMembershipService membershipService)
    {
        _membershipService = membershipService;
    }

    [HttpGet("status")]
    public ActionResult<MembershipStatusResponse> GetStatus(
        [FromQuery] DateOnly startDate,
        [FromQuery] DateOnly endDate)
    {
        if (startDate == default || endDate == default)
        {
            return BadRequest(
                "Start date and end date are required.");
        }

        if (endDate < startDate)
        {
            return BadRequest(
                "End date cannot be earlier than start date.");
        }

        var membership = new Membership(startDate, endDate);

        var response = new MembershipStatusResponse
        {
            StartDate = membership.StartDate,
            EndDate = membership.EndDate,
            IsActive = _membershipService
                .IsMembershipActive(membership),
            RemainingDays = _membershipService
                .GetRemainingDays(membership)
        };

        return Ok(response);
    }
}