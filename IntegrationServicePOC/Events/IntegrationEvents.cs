namespace IntegrationServicePOC.Events
{
    public class MemberCreatedEvent
    {
        public string CorrelationId { get; set; } = string.Empty;
        public string MemberId { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public class MemberSyncedEvent
    {
        public string CorrelationId { get; set; } = string.Empty;
        public string MemberId { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime SyncedAt { get; set; } = DateTime.UtcNow;
        public string? ErrorMessage { get; set; }
    }
}