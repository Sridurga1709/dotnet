using PolicyManagementApi.Data;
using PolicyManagementApi.Models;
using Microsoft.EntityFrameworkCore;

namespace PolicyManagementApi.Repositories
{
    public class PolicyRepository : IPolicyRepository
    {
        private readonly ApplicationDbContext dbContext;
        
        public PolicyRepository(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<Policy>> GetAllPoliciesAsync()
        {
            return await dbContext.Policies.ToListAsync();
        }

        public async Task<IEnumerable<Policy>> GetActivePoliciesAsync()
        {
            return await dbContext.Policies
                .Where(p => p.Status.ToLower() == "active")
                .ToListAsync();
        }

        public async Task<IEnumerable<Policy>> GetPoliciesByStatusAsync(string status)
        {
            return await dbContext.Policies
                .Where(p => p.Status.Equals(status, StringComparison.OrdinalIgnoreCase))
                .ToListAsync();
        }

        public async Task<IEnumerable<Policy>> SearchPoliciesAsync(decimal? minAmount, decimal? maxAmount)
        {
            var query = dbContext.Policies.AsQueryable();

            if (minAmount.HasValue)
            {
                query = query.Where(p => p.Amount >= minAmount.Value);
            }

            if (maxAmount.HasValue)
            {
                query = query.Where(p => p.Amount <= maxAmount.Value);
            }

            return await query.ToListAsync();
        }

        public async Task<Policy> GetPolicyByIdAsync(int id)
        {
            return await dbContext.Policies.FindAsync(id) ?? null!;
        }

        public async Task<Policy> AddPolicyAsync(Policy policy)
        {
            dbContext.Policies.Add(policy);
            await dbContext.SaveChangesAsync();
            return policy;
        }

        public async Task<Policy> UpdatePolicyAsync(Policy policy)
        {
            dbContext.Policies.Update(policy);
            await dbContext.SaveChangesAsync();
            return policy;
        }

        public async Task<Policy> UpdatePolicyStatusAsync(int id, string status)
        {
            var policy = await dbContext.Policies.FindAsync(id);
            if (policy == null) return null!;
            
            policy.Status = status;
            await dbContext.SaveChangesAsync();
            return policy;
        }
    }
}