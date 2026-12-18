using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TradeVibe.API.Common;
using TradeVibe.API.Dtos.Auth;
using TradeVibe.API.Dtos.Common;
using TradeVibe.API.Services.Interfaces;

namespace TradeVibe.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService) => _authService = authService;

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            var result = await _authService.RegisterAsync(dto);
            if (!result.Succeeded)
                return BadRequest(ApiResponse<object>.Fail(result.Message, result.Errors));

            return Ok(ApiResponse<object>.Ok(null, result.Message));
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var result = await _authService.LoginAsync(dto);
            if (!result.Succeeded)
                return Unauthorized(ApiResponse<object>.Fail(result.Message, result.Errors));

            return Ok(ApiResponse<AuthResult>.Ok(result, result.Message));
        }

        [HttpPost("refresh")]
        [AllowAnonymous]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenDto dto)
        {
            var result = await _authService.RefreshTokenAsync(dto.RefreshToken);
            if (!result.Succeeded)
                return Unauthorized(ApiResponse<object>.Fail(result.Message));

            return Ok(ApiResponse<AuthResult>.Ok(result));
        }

        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            await _authService.LogoutAsync(userId);
            return Ok(ApiResponse<object>.Ok(null, "Logged out successfully."));
        }

        [HttpGet("me")]
        [Authorize]
        public async Task<IActionResult> Me()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _authService.GetCurrentUserAsync(userId);
            if (user == null)
                return NotFound(ApiResponse<object>.Fail("User not found."));

            return Ok(ApiResponse<UserDto>.Ok(user));
        }
    }
}