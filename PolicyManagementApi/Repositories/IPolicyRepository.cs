using PolicyManagementApi.Models;

namespace PolicyManagementApi.Repositories
{
    public interface IPolicyRepository
    {
        Task<IEnumerable<Policy>> GetAllPoliciesAsync();
        Task<IEnumerable<Policy>> GetActivePoliciesAsync();
        Task<IEnumerable<Policy>> SearchPoliciesAsync(decimal? minAmount, decimal? maxAmount);
        Task<IEnumerable<Policy>> GetPoliciesByStatusAsync(string status);
        Task<Policy> GetPolicyByIdAsync(int id);
        Task<Policy> AddPolicyAsync(Policy policy);
        Task<Policy> UpdatePolicyAsync(Policy policy);
        Task<Policy> UpdatePolicyStatusAsync(int id, string status);
    }
}