using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PolicyManagementApi.Models {
    [Table("policyenrollments")]
    public class PolicyEnrollment
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("user_id")]
        [Required]
        public int UserId { get; set; }

        [ForeignKey("UserId")]
        public required User User { get; set; }

        [Column("policy_id")]
        [Required]
        public int PolicyId { get; set; }

        [ForeignKey("PolicyId")]
        public required Policy Policy { get; set; }

        [Column("status")]
        [Required(ErrorMessage = "Status is required.")]
        [StringLength(20, ErrorMessage = "Status cannot exceed 20 characters.")]
        public string Status { get; set; } = "Pending";

        [Column("requested_at")]
        [Required]
        public DateTimeOffset RequestedAt { get; set; }

        [Column("approved_at")]
        public DateTimeOffset? ApprovedAt { get; set; }
    }
}
