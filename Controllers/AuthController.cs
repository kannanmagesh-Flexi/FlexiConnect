using FlexiConnectApi.DTOs;
using FlexiConnectApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlexiConnectApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            try
            {
                var result = await _authService.RegisterAsync(registerDto);
                return Ok(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Traditional login endpoint - still works with username/password in body
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            try
            {
                var token = await _authService.LoginAsync(loginDto);
                return Ok(new { token });
            }
            catch (Exception ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }

        // New endpoint: Get token using Basic Authentication
        [HttpPost("token")]
        [Authorize(AuthenticationSchemes = "Basic")]
        public IActionResult GetToken()
        {
            try
            {
                // User is already authenticated via Basic Auth
                var username = User.Identity.Name;
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

                // Generate JWT token for the authenticated user
                var loginDto = new LoginDto
                {
                    Username = username,
                    Password = "" // Not needed as user is already validated
                };

                // You'll need to modify your AuthService to have a method that generates 
                // a token without password validation, or store the user object
                // For now, you can return user info

                return Ok(new
                {
                    message = "Authenticated successfully",
                    username = username,
                    userId = userId,
                    instructions = "Use the regular /login endpoint to get JWT token after Basic Auth verification"
                });
            }
            catch (Exception ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }

        // Alternative: Direct token generation after Basic Auth
        [HttpGet("get-token")]
        [Authorize(AuthenticationSchemes = "Basic")]
        public async Task<IActionResult> GetJwtToken()
        {
            try
            {
                var username = User.Identity.Name;

                // Generate JWT token directly
                var token = await _authService.GenerateTokenForUserAsync(username);

                return Ok(new { token, username });
            }
            catch (Exception ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }

        // Test endpoint protected by Bearer token
        [HttpGet("test")]
        [Authorize(AuthenticationSchemes = "Bearer")]
        public IActionResult Test()
        {
            return Ok(new
            {
                message = "You are authorized with Bearer token!",
                username = User.Identity.Name
            });
        }
    }
}