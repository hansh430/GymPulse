using GymPulse.Application.Interfaces;
using GymPulse.Application.Settings;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace GymPulse.API.Controllers;

[ApiController]
[Route("api/health")]
public class HealthController : ControllerBase
{
    private readonly GymSettings _gymSettings;
    private readonly IDateTimeProvider _dateTimeProvider;

    public HealthController(
        IOptions<GymSettings> gymSettings,
        IDateTimeProvider dateTimeProvider)
    {
        _gymSettings = gymSettings.Value;
        _dateTimeProvider = dateTimeProvider;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            application = "GymPulse API",
            gymName = _gymSettings.GymName,
            currency = _gymSettings.Currency,
            status = "Healthy",
            version = "1.0.0",
            timestamp = _dateTimeProvider.UtcNow
        });
    }
}