using PolicyManagementApi.DTOs;
using PolicyManagementApi.Models;
using PolicyManagementApi.Repositories;

namespace PolicyManagementApi.Services
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly IEnrollmentRepository enrollmentRepository;
        private readonly IPolicyRepository policyRepository;

        public EnrollmentService(IEnrollmentRepository enrollmentRepository, IPolicyRepository policyRepository)
        {
            this.enrollmentRepository = enrollmentRepository;
            this.policyRepository = policyRepository;
        }

        public async Task<EnrollmentResponseDto> CreateEnrollmentAsync(int userId, int policyId)
        {
            var policy = await policyRepository.GetPolicyByIdAsync(policyId);
            if (policy == null) return null!;

            var enrollment = new PolicyEnrollment
            {
                UserId = userId,
                PolicyId = policyId,
                Status = "Pending",
                RequestedAt = DateTimeOffset.UtcNow,
                User = null!,
                Policy = null!
            };

            var created = await enrollmentRepository.CreateEnrollmentAsync(enrollment);
            
            // Reload with navigation properties
            created = await enrollmentRepository.GetEnrollmentByIdAsync(created.Id);
            
            return MapToDto(created);
        }

        public async Task<IEnumerable<EnrollmentResponseDto>> GetMyEnrollmentsAsync(int userId)
        {
            var enrollments = await enrollmentRepository.GetEnrollmentsByUserIdAsync(userId);
            return enrollments.Select(MapToDto);
        }

        public async Task<IEnumerable<EnrollmentResponseDto>> GetEnrollmentsByStatusAsync(string status)
        {
            var enrollments = await enrollmentRepository.GetEnrollmentsByStatusAsync(status);
            return enrollments.Select(MapToDto);
        }

        public async Task<EnrollmentResponseDto> ApproveEnrollmentAsync(int enrollmentId)
        {
            var enrollment = await enrollmentRepository.GetEnrollmentByIdAsync(enrollmentId);
            if (enrollment == null) return null!;

            enrollment.Status = "Approved";
            enrollment.ApprovedAt = DateTimeOffset.UtcNow;
            
            await enrollmentRepository.UpdateEnrollmentAsync(enrollment);
            return MapToDto(enrollment);
        }

        public async Task<EnrollmentResponseDto> RejectEnrollmentAsync(int enrollmentId)
        {
            var enrollment = await enrollmentRepository.GetEnrollmentByIdAsync(enrollmentId);
            if (enrollment == null) return null!;

            enrollment.Status = "Rejected";
            enrollment.ApprovedAt = DateTimeOffset.UtcNow;
            
            await enrollmentRepository.UpdateEnrollmentAsync(enrollment);
            return MapToDto(enrollment);
        }

        private EnrollmentResponseDto MapToDto(PolicyEnrollment enrollment)
        {
            return new EnrollmentResponseDto
            {
                Id = enrollment.Id,
                UserId = enrollment.UserId,
                UserName = enrollment.User?.Name ?? string.Empty,
                UserEmail = enrollment.User?.Email ?? string.Empty,
                PolicyId = enrollment.PolicyId,
                PolicyName = enrollment.Policy?.Name ?? string.Empty,
                PolicyAmount = enrollment.Policy?.Amount ?? 0,
                Status = enrollment.Status,
                RequestedAt = enrollment.RequestedAt,
                ApprovedAt = enrollment.ApprovedAt
            };
        }
    }
}