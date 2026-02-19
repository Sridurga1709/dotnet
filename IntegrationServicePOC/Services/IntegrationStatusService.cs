using System.Collections.Concurrent;
using IntegrationServicePOC.Models;

namespace IntegrationServicePOC.Services
{
    public interface IIntegrationStatusService
    {
        void SetStatus(string correlationId, IntegrationStatus status, string? message = null);
        (IntegrationStatus Status, string? Message) GetStatus(string correlationId);
        bool IsProcessed(string correlationId);
        void MarkAsProcessed(string correlationId);
    }

    public class IntegrationStatusService : IIntegrationStatusService
    {
        private readonly ConcurrentDictionary<string, (IntegrationStatus Status, string? Message)> statusStore = new();
        private readonly ConcurrentDictionary<string, bool> processedItems = new();
        private readonly ILogger<IntegrationStatusService> logger;

        public IntegrationStatusService(ILogger<IntegrationStatusService> logger)
        {
            logger = logger;
        }

        public void SetStatus(string correlationId, IntegrationStatus status, string? message = null)
        {
            statusStore.AddOrUpdate(correlationId, (status, message), (key, existing) => (status, message));
            logger.LogInformation("Status updated for CorrelationId: {CorrelationId} to {Status}", correlationId, status);
        }

        public (IntegrationStatus Status, string? Message) GetStatus(string correlationId)
        {
            if (statusStore.TryGetValue(correlationId, out var status))
            {
                return status;
            }

            logger.LogWarning("Status not found for CorrelationId: {CorrelationId}", correlationId);
            return (IntegrationStatus.Pending, "Status not found");
        }

        public bool IsProcessed(string correlationId)
        {
            return processedItems.ContainsKey(correlationId);
        }

        public void MarkAsProcessed(string correlationId)
        {
            processedItems.TryAdd(correlationId, true);
            logger.LogInformation("Marked as processed for CorrelationId: {CorrelationId}", correlationId);
        }
    }
}