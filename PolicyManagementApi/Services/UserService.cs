using PolicyManagementApi.Models;
using PolicyManagementApi.DTOs;
using PolicyManagementApi.Repositories;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace PolicyManagementApi.Services {
    public interface IUserService {
        Task<UserResponseDto> RegisterAsync(UserRegisterDto dto);
        Task<AuthResponseDto> LoginAsync(UserLoginDto dto);
        Task<List<UserResponseDto>> GetAllAsync();
        Task<UserResponseDto> GetByIdAsync(int id);
    }

    public class UserService : IUserService {
        private readonly IUserRepository userRepo;
        private readonly IPasswordHasher<User> passwordHasher;
        private readonly IJwtTokenService jwtService;

        public UserService(IUserRepository repo, IPasswordHasher<User> hasher, IJwtTokenService jwtService) {
            userRepo = repo;
            passwordHasher = hasher;
            this.jwtService = jwtService;
        }

        public async Task<UserResponseDto> RegisterAsync(UserRegisterDto dto) {
            if (await userRepo.ExistsByEmailAsync(dto.Email)) return null!;
            var user = new User {
                Name = dto.Name,
                Email = dto.Email,
                Role = dto.Role
            };
            user.PasswordHash = passwordHasher.HashPassword(user, dto.Password);
            await userRepo.AddAsync(user);
            return new UserResponseDto {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role
            };
        }

        public async Task<AuthResponseDto> LoginAsync(UserLoginDto dto) {
            var user = await userRepo.GetByEmailAsync(dto.Email);
            if (user == null) return null!;
            var result = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
            if (result != PasswordVerificationResult.Success) return null!;
            var token = jwtService.GenerateToken(user);
            return new AuthResponseDto {
                Token = token,
                User = new UserResponseDto {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email,
                    Role = user.Role
                }
            };
        }

        public async Task<List<UserResponseDto>> GetAllAsync() {
            var users = await userRepo.GetAllAsync();
            var dtos = new List<UserResponseDto>();
            foreach (var user in users) {
                dtos.Add(new UserResponseDto {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email,
                    Role = user.Role
                });
            }
            return dtos;
        }

        public async Task<UserResponseDto> GetByIdAsync(int id) {
            var user = await userRepo.GetByIdAsync(id);
            if (user == null) return null!;
            return new UserResponseDto {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role
            };
        }
    }
}
