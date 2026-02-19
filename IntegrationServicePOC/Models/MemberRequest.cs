namespace IntegrationServicePOC.Models
{
    public class MemberRequest
    {
        public string MemberId { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
    }

    public class IntegrationResponse
    {
        public string CorrelationId { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }

    public class StatusResponse
    {
        public string CorrelationId { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string? Message { get; set; }
    }

    public class HealthResponse
    {
        public string Status { get; set; } = "OK";
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }

    public enum IntegrationStatus
    {
        Pending,
        Processing,
        Completed,
        Failed
    }
}

