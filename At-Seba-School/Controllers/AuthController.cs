using BLL.Services.Interfaces.UserServic;
using DAL.Entities;
using DAL.Repositories.Interfaces.Public;
using MapsterMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shared_Layer.API_Responses;
using Shared_Layer.DTOs;

namespace At_Seba_School.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;

        public AuthController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var result = await _userService.GetUserByIdAsync(id);
            if (!result.Success)
            {
                return NotFound(result);
            }
            return Ok(result);
        }

        [HttpGet("{id}/profile")]
        public async Task<IActionResult> GetUserProfile(int id)
        {
            var result = await _userService.GetUserProfileAsync(id);
            if (!result.Success)
            {
                return NotFound(result);
            }
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var result = await _userService.GetAllUsersAsync();
            return Ok(result);
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterUserDto registerDto)
        {
            // [Security Note]: This MVP implementation stores passwords in plaintext.
            // In a production environment, you must hash and salt passwords using a strong algorithm.
            // Consider using ASP.NET Core Identity for a secure and complete solution.
            if (!ModelState.IsValid)
            {
                return BadRequest(Result<UserDto?>.Fail("Invalid registration data."));
            }

            var result = await _userService.RegisterAsync(registerDto);

            if (!result.Success)
            {
                // Returns a 400 Bad Request if the email is already taken.
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto loginDto)
        {
            // [Security Note]: This MVP implementation validates against a plaintext password.
            // This is insecure and should be replaced with a password hash comparison in production.
            if (!ModelState.IsValid)
            {
                return BadRequest(Result<UserDto?>.Fail("Invalid login data."));
            }

            var result = await _userService.LoginAsync(loginDto);

            if (!result.Success)
            {
                // Returns a 400 Bad Request for invalid credentials.
                return BadRequest(result);
            }

            return Ok(result);
        }
    }
}
