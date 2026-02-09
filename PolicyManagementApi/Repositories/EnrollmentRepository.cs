using PolicyManagementApi.Data;
using PolicyManagementApi.Models;
using Microsoft.EntityFrameworkCore;

namespace PolicyManagementApi.Repositories
{
    public class EnrollmentRepository : IEnrollmentRepository
    {
        private readonly ApplicationDbContext dbContext;

        public EnrollmentRepository(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<PolicyEnrollment> CreateEnrollmentAsync(PolicyEnrollment enrollment)
        {
            dbContext.PolicyEnrollments.Add(enrollment);
            await dbContext.SaveChangesAsync();
            return enrollment;
        }

        public async Task<IEnumerable<PolicyEnrollment>> GetEnrollmentsByUserIdAsync(int userId)
        {
            return await dbContext.PolicyEnrollments
                .Include(e => e.Policy)
                .Include(e => e.User)
                .Where(e => e.UserId == userId)
                .ToListAsync();
        }

        public async Task<IEnumerable<PolicyEnrollment>> GetEnrollmentsByStatusAsync(string status)
        {
            return await dbContext.PolicyEnrollments
                .Include(e => e.Policy)
                .Include(e => e.User)
                .Where(e => e.Status.ToLower() == status.ToLower())
                .ToListAsync();
        }

        public async Task<PolicyEnrollment> GetEnrollmentByIdAsync(int id)
        {
            return await dbContext.PolicyEnrollments
                .Include(e => e.Policy)
                .Include(e => e.User)
                .FirstOrDefaultAsync(e => e.Id == id) ?? null!;
        }

        public async Task<PolicyEnrollment> UpdateEnrollmentAsync(PolicyEnrollment enrollment)
        {
            dbContext.PolicyEnrollments.Update(enrollment);
            Console.WriteLine(enrollment);
            await dbContext.SaveChangesAsync();
            return enrollment;
        }
    }
}