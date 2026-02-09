namespace PolicyManagementApi.DTOs {
    public class EnrollmentRequestDto {
        public int PolicyId { get; set; }
    }

    public class EnrollmentResponseDto {
        public int Id { get; set; }
        public int UserId { get; set; }
        public required string UserName { get; set; }
        public required string UserEmail { get; set; }
        public int PolicyId { get; set; }
        public required string PolicyName { get; set; }
        public int PolicyAmount { get; set; }
        public required string Status { get; set; }
        public DateTimeOffset RequestedAt { get; set; }
        public DateTimeOffset? ApprovedAt { get; set; }
    }
}