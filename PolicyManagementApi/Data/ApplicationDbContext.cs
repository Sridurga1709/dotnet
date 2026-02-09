using Microsoft.EntityFrameworkCore;
using PolicyManagementApi.Models;

namespace PolicyManagementApi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options){}

        public DbSet<Policy> Policies { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<PolicyEnrollment> PolicyEnrollments { get; set; }
    }
}