namespace PolicyManagementApi.DTOs {
    public class UserRegisterDto {
        public required string Name { get; set; }
        public required string Email { get; set; }   
        public required string Password { get; set; }
        public string Role { get; set; } = "User";
    }

    public class UserLoginDto {
        public required string Email { get; set; }
        public required string Password { get; set; }
    }

    public class UserResponseDto {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Role { get; set; }
    }

    public class AuthResponseDto {
        public required string Token { get; set; }
        public required UserResponseDto User { get; set; }
    }
}
