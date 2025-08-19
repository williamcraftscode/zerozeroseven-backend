using System.Security.Claims;
using Backend.Abstract;
using Backend.DTOs;
using Backend.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        /// <summary>
        /// Register a new agent
        /// </summary>
        [HttpPost("signup")]
        public async Task<ActionResult> SignUp([FromBody] SignUpDTO model)
        {
            var result = await _authService.SignUpAsync(model);
            return !result.IsSuccess ? BadRequest(result) : Ok(result);
        }

        /// <summary>
        /// Confirm agents email address
        /// </summary>
        [HttpGet("confirm-email")]
        public async Task<ActionResult> ConfirmEmail([FromQuery] string userId, [FromQuery] string token)
        {
            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(token))
            {
                return BadRequest(Result<AuthenticationResult>.Error("Invalid confirmation parameters"));
            }

            var result = await _authService.ConfirmEmailAsync(userId, token);
            return !result.IsSuccess ? BadRequest(result) : Ok(result);

        }

        /// <summary>
        /// Login and authenticate an agent
        /// </summary>
        [HttpPost("login")]
        public async Task<ActionResult> Login([FromBody] LoginDTO model)
        {
            var result = await _authService.LoginAsync(model);
            return !result.IsSuccess ? Unauthorized(result) : Ok(result);
        }

        /// <summary>
        /// Refresh access and refresh tokens
        /// </summary>
        [HttpPost("refresh-token")]
        public async Task<ActionResult> RefreshToken([FromBody] RefreshTokenDTO dto)
        {
            var result = await _authService.RefreshTokenAsync(dto);
            return !result.IsSuccess ? BadRequest(result) : Ok(result);
        }

        [HttpPost("logout")]
        public async Task<ActionResult> Logout()
        {
            var userId = User.GetUserId();
            var result = await _authService.LogoutAsync(userId);
            return !result.IsSuccess ? BadRequest(result) : Ok(result);
        }
    }
}