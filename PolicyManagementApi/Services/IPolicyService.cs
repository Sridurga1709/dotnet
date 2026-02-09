using PolicyManagementApi.Models;
using PolicyManagementApi.DTOs;

namespace PolicyManagementApi.Services
{
    public interface IPolicyService
    {
        Task<IEnumerable<Policy>> GetAllPoliciesAsync();
        Task<IEnumerable<Policy>> GetActivePoliciesAsync();
        Task<IEnumerable<Policy>> SearchPoliciesAsync(decimal? minAmount, decimal? maxAmount);
        Task<IEnumerable<Policy>> GetPoliciesByStatusAsync(string status);
        Task<Policy> GetPolicyByIdAsync(int id);
        Task<Policy> AddPolicyAsync(PolicyCreateDto dto);
        Task<Policy> UpdatePolicyAsync(int id, PolicyUpdateDto dto);
        Task<Policy> UpdatePolicyStatusAsync(int id, PolicyStatusUpdateDto dto);
    }
}