namespace PolicyManagementApi.DTOs {
    public class PolicyCreateDto {
        public required string Name { get; set; }
        public int Amount { get; set; }
        public string? Description { get; set; }
        public string Status { get; set; } = "Active";
    }

    public class PolicyUpdateDto {
        public required string Name { get; set; }
        public required int Amount { get; set; }
        public required string Description { get; set; }
    }

    public class PolicyStatusUpdateDto {
        public required string Status { get; set; }
    }

    public class PolicyResponseDto {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int Amount { get; set; }
        public string? Status { get; set; }
        public string? Description { get; set; }
    }
}