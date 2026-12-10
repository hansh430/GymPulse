using Microsoft.AspNetCore.Mvc;

namespace GymPulse.API.Controllers
{
    [ApiController]
    [Route("api/health")]
    public class HealthController: ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new
            {
                application = "GymPulse.API",
                status = "Healthy",
                version = "1.0.0",
                timestamp = DateTime.UtcNow
            });
        }
    }
}
