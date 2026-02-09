using PolicyManagementApi.Models;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace PolicyManagementApi.Repositories {
    public interface IUserRepository {
        Task<User> GetByEmailAsync(string email);
        Task<User> GetByIdAsync(int id);
        Task<List<User>> GetAllAsync();
        Task AddAsync(User user);
        Task<bool> ExistsByEmailAsync(string email);
    }
}
