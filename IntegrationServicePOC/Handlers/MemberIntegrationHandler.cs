using IntegrationServicePOC.Events;
using IntegrationServicePOC.Messaging;
using IntegrationServicePOC.Models;
using IntegrationServicePOC.Services;

namespace IntegrationServicePOC.Handlers {

    public class MemberIntegrationHandler : BackgroundService{
        private readonly IMessageBus messageBus;
        private readonly IIicsClient iicsClient;
        private readonly IIntegrationStatusService statusService;
        private readonly ILogger<MemberIntegrationHandler> logger;
        private const int MaxRetryAttempts = 3;

        public MemberIntegrationHandler(
            IMessageBus messageBus, 
            IIicsClient iicsClient,
            IIntegrationStatusService statusService,
            ILogger<MemberIntegrationHandler> logger)
        {
            this.messageBus = messageBus;
            this.iicsClient = iicsClient;
            this.statusService = statusService;
            this.logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            logger.LogInformation("Member Integration Handler started");

            // Subscribe to MemberCreatedEvent
            messageBus.Subscribe<MemberCreatedEvent>(HandleMemberCreatedEventAsync);

            // Keep the service running
            while (!stoppingToken.IsCancellationRequested)
            {
                await Task.Delay(1000, stoppingToken);
            }
        }

        private async Task HandleMemberCreatedEventAsync(MemberCreatedEvent eventData)
        {
            logger.LogInformation("Handling MemberCreatedEvent for CorrelationId: {CorrelationId}, MemberId: {MemberId}", 
                eventData.CorrelationId, eventData.MemberId);

            // Check for idempotency
            if (statusService.IsProcessed(eventData.CorrelationId))
            {
                logger.LogInformation("Event already processed for CorrelationId: {CorrelationId}", eventData.CorrelationId);
                return;
            }

            // Mark as processed to prevent duplicate processing
            statusService.MarkAsProcessed(eventData.CorrelationId);
            
            // Update status to Processing
            statusService.SetStatus(eventData.CorrelationId, IntegrationStatus.Processing);

            var success = false;
            var lastError = string.Empty;

            // Retry logic
            for (var attempt = 1; attempt <= MaxRetryAttempts; attempt++)
            {
                try
                {
                    logger.LogInformation("Attempt {Attempt} of {MaxAttempts} for CorrelationId: {CorrelationId}", 
                        attempt, MaxRetryAttempts, eventData.CorrelationId);

                    success = await iicsClient.SendMemberDataAsync(eventData.MemberId, eventData.FirstName, eventData.LastName);
                    
                    if (success)
                    {
                        logger.LogInformation("Successfully sent data to IICS on attempt {Attempt} for CorrelationId: {CorrelationId}", 
                            attempt, eventData.CorrelationId);
                        break;
                    }
                    else
                    {
                        lastError = $"IICS call failed on attempt {attempt}";
                        logger.LogWarning("IICS call failed on attempt {Attempt} for CorrelationId: {CorrelationId}", 
                            attempt, eventData.CorrelationId);
                    }
                }
                catch (Exception ex)
                {
                    lastError = ex.Message;
                    logger.LogError(ex, "Exception on attempt {Attempt} for CorrelationId: {CorrelationId}", 
                        attempt, eventData.CorrelationId);
                }

                if (attempt < MaxRetryAttempts)
                {
                    var delay = TimeSpan.FromSeconds(Math.Pow(2, attempt)); // Exponential backoff
                    await Task.Delay(delay);
                }
            }

            // Update final status and publish result event
            if (success)
            {
                statusService.SetStatus(eventData.CorrelationId, IntegrationStatus.Completed, "Successfully synced with IICS");
                
                var syncedEvent = new MemberSyncedEvent
                {
                    CorrelationId = eventData.CorrelationId,
                    MemberId = eventData.MemberId,
                    Status = "Completed"
                };

                await messageBus.PublishAsync(syncedEvent);
                logger.LogInformation("Published MemberSyncedEvent for successful integration. CorrelationId: {CorrelationId}", 
                    eventData.CorrelationId);
            }
            else
            {
                statusService.SetStatus(eventData.CorrelationId, IntegrationStatus.Failed, 
                    $"Failed after {MaxRetryAttempts} attempts. Last error: {lastError}");
                
                var syncedEvent = new MemberSyncedEvent
                {
                    CorrelationId = eventData.CorrelationId,
                    MemberId = eventData.MemberId,
                    Status = "Failed",
                    ErrorMessage = lastError
                };

                await messageBus.PublishAsync(syncedEvent);
                logger.LogError("Published MemberSyncedEvent for failed integration. CorrelationId: {CorrelationId}, Error: {Error}", 
                    eventData.CorrelationId, lastError);
            }
        }
    }
}