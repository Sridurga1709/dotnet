using PolicyManagementApi.DTOs;
using PolicyManagementApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace PolicyManagementApi.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase {
        private readonly IUserService userService;
        public UserController(IUserService service) {
            this.userService = service;
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] UserRegisterDto dto) {
            var user = await userService.RegisterAsync(dto);
            if (user == null) return BadRequest("Email already exists.");
            return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] UserLoginDto dto) {
            var auth = await userService.LoginAsync(dto);
            if (auth == null) return Unauthorized("Invalid credentials.");
            return Ok(auth);
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAll() {
            var users = await userService.GetAllAsync();
            return Ok(users);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetById(int id) {
            var user = await userService.GetByIdAsync(id);
            if (user == null) return NotFound();
            return Ok(user);
        }

        [HttpGet("admin")]
        [Authorize(Roles = "Admin")]
        public IActionResult AdminOnly() {
            return Ok("Admin access granted.");
        }
    }
}
