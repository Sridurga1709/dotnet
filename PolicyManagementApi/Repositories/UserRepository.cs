using PolicyManagementApi.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Collections.Generic;
using PolicyManagementApi.Data;

namespace PolicyManagementApi.Repositories {
    public class UserRepository : IUserRepository {
        private readonly ApplicationDbContext dbContext;
        public UserRepository(Data.ApplicationDbContext context) {
            dbContext = context;
        }

        public async Task<User> GetByEmailAsync(string email) {
            return await dbContext.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User> GetByIdAsync(int id) {
            return await dbContext.Users.FindAsync(id);
        }

        public async Task<List<User>> GetAllAsync() {
            return await dbContext.Users.ToListAsync();
        }

        public async Task AddAsync(User user) {
            await dbContext.Users.AddAsync(user);
            await dbContext.SaveChangesAsync();
        }

        public async Task<bool> ExistsByEmailAsync(string email) {
            return await dbContext.Users.AnyAsync(u => u.Email == email);
        }
    }
}
