using PolicyManagementApi.DTOs;

namespace PolicyManagementApi.Services
{
    public interface IEnrollmentService
    {
        Task<EnrollmentResponseDto> CreateEnrollmentAsync(int userId, int policyId);
        Task<IEnumerable<EnrollmentResponseDto>> GetMyEnrollmentsAsync(int userId);
        Task<IEnumerable<EnrollmentResponseDto>> GetEnrollmentsByStatusAsync(string status);
        Task<EnrollmentResponseDto> ApproveEnrollmentAsync(int enrollmentId);
        Task<EnrollmentResponseDto> RejectEnrollmentAsync(int enrollmentId);
    }
}