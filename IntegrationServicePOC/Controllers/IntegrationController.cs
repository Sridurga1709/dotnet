using Microsoft.AspNetCore.Mvc;
using IntegrationServicePOC.Events;
using IntegrationServicePOC.Messaging;
using IntegrationServicePOC.Models;
using IntegrationServicePOC.Services;

namespace IntegrationServicePOC.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class IntegrationController : ControllerBase
    {
        private readonly IMessageBus messageBus;
        private readonly IIntegrationStatusService statusService;
        private readonly ILogger<IntegrationController> logger;

        public IntegrationController(
            IMessageBus messageBus,
            IIntegrationStatusService statusService,
            ILogger<IntegrationController> logger)
        {
            this.messageBus = messageBus;
            this.statusService = statusService;
            this.logger = logger;
        }

        [HttpPost("member")]
        public async Task<ActionResult<IntegrationResponse>> TriggerIntegration([FromBody] MemberRequest request)
        {
            try
            {
                logger.LogInformation("Received integration request for MemberId: {MemberId}", request.MemberId);

                // Validate request
                if (string.IsNullOrWhiteSpace(request.MemberId) ||
                    string.IsNullOrWhiteSpace(request.FirstName) ||
                    string.IsNullOrWhiteSpace(request.LastName))
                {
                    logger.LogWarning("Invalid request received. Missing required fields.");
                    return BadRequest("MemberId, FirstName, and LastName are required.");
                }

                // Generate correlation ID
                var correlationId = Guid.NewGuid().ToString();

                // Set initial status
                statusService.SetStatus(correlationId, IntegrationStatus.Pending);

                // Create and publish event
                var memberCreatedEvent = new MemberCreatedEvent
                {
                    CorrelationId = correlationId,
                    MemberId = request.MemberId,
                    FirstName = request.FirstName,
                    LastName = request.LastName
                };

                await messageBus.PublishAsync(memberCreatedEvent);

                var response = new IntegrationResponse
                {
                    CorrelationId = correlationId,
                    Status = IntegrationStatus.Pending.ToString()
                };

                logger.LogInformation("Integration triggered successfully. CorrelationId: {CorrelationId}, MemberId: {MemberId}",
                    correlationId, request.MemberId);

                return Ok(response);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error triggering integration for MemberId: {MemberId}", request.MemberId);
                return StatusCode(500, "Internal server error occurred while processing the request.");
            }
        }

        [HttpGet("status/{correlationId}")]
        public ActionResult<StatusResponse> GetIntegrationStatus(string correlationId)
        {
            try
            {
                logger.LogInformation("Status request received for CorrelationId: {CorrelationId}", correlationId);

                if (string.IsNullOrWhiteSpace(correlationId))
                {
                    return BadRequest("CorrelationId is required.");
                }

                var (status, message) = statusService.GetStatus(correlationId);

                var response = new StatusResponse
                {
                    CorrelationId = correlationId,
                    Status = status.ToString(),
                    Message = message
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error retrieving status for CorrelationId: {CorrelationId}", correlationId);
                return StatusCode(500, "Internal server error occurred while retrieving status.");
            }
        }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class HealthController : ControllerBase
    {
        private readonly ILogger<HealthController> logger;

        public HealthController(ILogger<HealthController> logger)
        {
            logger = logger;
        }

        [HttpGet]
        public ActionResult<HealthResponse> Get()
        {
            logger.LogInformation("Health check requested");

            var response = new HealthResponse();
            return Ok(response);
        }
    }
}