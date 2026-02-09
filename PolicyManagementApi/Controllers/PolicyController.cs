using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using PolicyManagementApi.Filters;
using PolicyManagementApi.Services;
using PolicyManagementApi.DTOs;
using PolicyManagementApi.Models;
using System.Security.Claims;

namespace PolicyManagementApi.Controllers {

    [ApiController]
    [ServiceFilter(typeof(GlobalResponseFilter))]
    [ServiceFilter(typeof(PerformanceActionFilter))]
    [Route("api")]
    public class PolicyController : ControllerBase {

        private readonly IPolicyService policyService;
        private readonly IEnrollmentService enrollmentService;

        public PolicyController(IPolicyService policyService, IEnrollmentService enrollmentService) {
            this.policyService = policyService;
            this.enrollmentService = enrollmentService;
        }

        // Get Available Policies (User) - Returns only active policies
        [HttpGet("policies")]
        [Authorize]
        public async Task<ActionResult<IEnumerable<Policy>>> GetAvailablePolicies() {
            var policies = await policyService.GetActivePoliciesAsync();
            return Ok(policies);
        }

        // Request Policy Enrollment (User)
        [HttpPost("policies/{policyId}/enroll")]
        [Authorize]
        public async Task<ActionResult<EnrollmentResponseDto>> EnrollInPolicy(int policyId) {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            
            if (userId == 0) {
                return Unauthorized("User ID not found in token.");
            }

            var enrollment = await enrollmentService.CreateEnrollmentAsync(userId, policyId);
            
            if (enrollment == null) {
                return NotFound("Policy not found.");
            }

            return Ok(enrollment);
        }

        // View My Enrollments (User)
        [HttpGet("my/enrollments")]
        [Authorize]
        public async Task<ActionResult<IEnumerable<EnrollmentResponseDto>>> GetMyEnrollments() {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            
            if (userId == 0) {
                return Unauthorized("User ID not found in token.");
            }

            var enrollments = await enrollmentService.GetMyEnrollmentsAsync(userId);
            return Ok(enrollments);
        }

        // Add Policy (Admin)
        [HttpPost("admin/policies")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Policy>> AddPolicy([FromBody] PolicyCreateDto dto) {
            var policy = await policyService.AddPolicyAsync(dto);
            return CreatedAtAction(nameof(GetPolicyById), new { id = policy.Id }, policy);
        }

        // Update Policy (Admin)
        [HttpPut("admin/policies/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Policy>> UpdatePolicy(int id, [FromBody] PolicyUpdateDto dto) {
            var policy = await policyService.UpdatePolicyAsync(id, dto);
            
            if (policy == null) {
                return NotFound("Policy not found.");
            }

            return Ok(policy);
        }

        // Activate / Deactivate Policy (Admin)
        [HttpPatch("admin/policies/{id}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Policy>> UpdatePolicyStatus(int id, [FromBody] PolicyStatusUpdateDto dto) {
            var policy = await policyService.UpdatePolicyStatusAsync(id, dto);
            
            if (policy == null) {
                return NotFound("Policy not found.");
            }

            return Ok(policy);
        }

        // View Pending Enrollments (Admin)
        [HttpGet("admin/enrollments")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<EnrollmentResponseDto>>> GetEnrollmentsByStatus([FromQuery] string status = "Pending") {
            var enrollments = await enrollmentService.GetEnrollmentsByStatusAsync(status);
            return Ok(enrollments);
        }

        // Approve Enrollment (Admin)
        [HttpPost("admin/enrollments/{id}/approve")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<EnrollmentResponseDto>> ApproveEnrollment(int id) {
            var enrollment = await enrollmentService.ApproveEnrollmentAsync(id);
            
            if (enrollment == null) {
                return NotFound("Enrollment not found.");
            }

            return Ok(enrollment);
        }

        // Reject Enrollment (Admin)
        [HttpPost("admin/enrollments/{id}/reject")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<EnrollmentResponseDto>> RejectEnrollment(int id) {
            var enrollment = await enrollmentService.RejectEnrollmentAsync(id);
            
            if (enrollment == null) {
                return NotFound("Enrollment not found.");
            }

            return Ok(enrollment);
        }

        [HttpGet("admin/policies")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<Policy>>> GetAllPolicies() {
            var policies = await policyService.GetAllPoliciesAsync();
            return Ok(policies);
        }

        [HttpGet("policy/{id}")]
        public async Task<ActionResult<Policy>> GetPolicyById(int id) {
            var policy = await policyService.GetPolicyByIdAsync(id);
            if (policy == null) {
                return NotFound();
            }
            return Ok(policy);
        }

        [HttpGet("policy/search")]
        public async Task<ActionResult<IEnumerable<Policy>>> SearchPolicies([FromQuery] decimal? minAmount, [FromQuery] decimal? maxAmount) {
            var policies = await policyService.SearchPoliciesAsync(minAmount, maxAmount);
            return Ok(policies);
        }

        [HttpGet("admin/policy/status")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<Policy>>> GetPoliciesByStatus([FromQuery] string status) {
            var policies = await policyService.GetPoliciesByStatusAsync(status);
            return Ok(policies);
        }
    }
}