using Mediator.Mediator;
using Mediator.TestServices;
using Microsoft.AspNetCore.Mvc;

namespace Mediator.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private readonly ILogger<WeatherForecastController> _logger;

        // Interacting with services directly from the controller - will be resolved with mediator pattern
        private readonly IEmailService _emailService;
        private readonly IAuditService _auditService;

        // Using mediator - we do not need services here anymore
        private readonly IMediator _mediator;

        public WeatherForecastController(IMediator mediator, ILogger<WeatherForecastController> logger, IAuditService auditService, IEmailService emailService)
        {
            _logger = logger;
            _auditService = auditService;
            _emailService = emailService;
            _mediator = mediator;
        }

        [HttpGet("Test")]
        public async Task<bool> Test()
        {
            return await _mediator.Send(new SendEmailCommand());
        }
    }
}
