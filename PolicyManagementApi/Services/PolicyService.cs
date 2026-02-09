using Microsoft.AspNetCore.Http.HttpResults;
using PolicyManagementApi.Models;
using PolicyManagementApi.DTOs;
using PolicyManagementApi.Repositories;

namespace PolicyManagementApi.Services
{
    public class PolicyService : IPolicyService
    {
        private readonly IPolicyRepository policyRepository;
        
        public PolicyService(IPolicyRepository policyRepository)
        {
            this.policyRepository = policyRepository;
        }

        public Task<IEnumerable<Policy>> GetAllPoliciesAsync()
        {
            return policyRepository.GetAllPoliciesAsync();
        }

        public Task<IEnumerable<Policy>> GetActivePoliciesAsync()
        {
            return policyRepository.GetActivePoliciesAsync();
        }

        public Task<IEnumerable<Policy>> GetPoliciesByStatusAsync(string status)
        {
            return policyRepository.GetPoliciesByStatusAsync(status);
        }

        public Task<IEnumerable<Policy>> SearchPoliciesAsync(decimal? minAmount, decimal? maxAmount)
        {
            return policyRepository.SearchPoliciesAsync(minAmount, maxAmount);
        }

        public Task<Policy> GetPolicyByIdAsync(int id)
        {
            return policyRepository.GetPolicyByIdAsync(id);
        }

        public async Task<Policy> AddPolicyAsync(PolicyCreateDto dto)
        {
            var policy = new Policy
            {
                Name = dto.Name,
                Amount = dto.Amount,
                Description = dto.Description ?? string.Empty,
                Status = dto.Status
            };
            return await policyRepository.AddPolicyAsync(policy);
        }

        public async Task<Policy> UpdatePolicyAsync(int id, PolicyUpdateDto dto)
        {
            var policy = await policyRepository.GetPolicyByIdAsync(id);
            if (policy == null) return null!;

            policy.Name = dto.Name;
            policy.Amount = dto.Amount;
            policy.Description = dto.Description;

            return await policyRepository.UpdatePolicyAsync(policy);
        }

        public async Task<Policy> UpdatePolicyStatusAsync(int id, PolicyStatusUpdateDto dto)
        {
            return await policyRepository.UpdatePolicyStatusAsync(id, dto.Status);
        }
    }
}