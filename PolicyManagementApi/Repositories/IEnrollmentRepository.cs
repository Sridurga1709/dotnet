using PolicyManagementApi.Models;

namespace PolicyManagementApi.Repositories
{
    public interface IEnrollmentRepository
    {
        Task<PolicyEnrollment> CreateEnrollmentAsync(PolicyEnrollment enrollment);
        Task<IEnumerable<PolicyEnrollment>> GetEnrollmentsByUserIdAsync(int userId);
        Task<IEnumerable<PolicyEnrollment>> GetEnrollmentsByStatusAsync(string status);
        Task<PolicyEnrollment> GetEnrollmentByIdAsync(int id);
        Task<PolicyEnrollment> UpdateEnrollmentAsync(PolicyEnrollment enrollment);
    }
}