using Backend.Abstract;
using Backend.DTOs;
using Backend.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PingsController(IPingService pingService, ILogger<PingsController> logger) : ControllerBase
    {
        private readonly IPingService _pingService = pingService ?? throw new ArgumentNullException(nameof(pingService));
        private readonly ILogger<PingsController> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        /// <summary>
        /// Api endpoint to get all pings
        /// (Admins can see all pings, agents can only see their own)
        /// </summary>
        [HttpGet]
        public async Task<ActionResult> GetPings()
        {
            var userId = User.GetUserId();
            var isAdmin = User.HasRole("Administrator");

            if (string.IsNullOrEmpty(userId)) return Unauthorized(Result<List<PingResponseDTO>>.Error("Invalid token"));

            var result = await _pingService.GetPingsAsync(userId, isAdmin);
            return !result.IsSuccess ? BadRequest(result) : Ok(result);
        }

        /// <summary>
        /// Api endpoint to get the 3 latest pings
        /// </summary>
        [HttpGet("latest")]
        public async Task<ActionResult> GetLatest()
        {
            var result = await _pingService.GetLatestPingsAsync();
            return !result.IsSuccess ? BadRequest(result) : Ok(result);
        }

        /// <summary>
        /// Api endpoint to create a new ping
        /// </summary>
        [HttpPost]
        public async Task<ActionResult> CreatePing([FromBody] CreatePingDTO request)
        {
            var userId = User.GetUserId();
            request.UserId = userId;
            var result = await _pingService.CreatePingAsync(request);
            if (!result.IsSuccess) return BadRequest(result);

            return Created($"/api/pings/{result.Data!.Id}", result);
        }

        /// <summary>
        /// Api endpoint to create a response ping
        /// </summary>
        [HttpPost("{parentPingId}")]
        public async Task<ActionResult> CreateResponsePing(string parentPingId, [FromBody] CreateResponsePingDTO request)
        {
            var userId = User.GetUserId();
            request.UserId = userId;

            var result = await _pingService.CreateResponsePingAsync(parentPingId, request);
            return !result.IsSuccess ? BadRequest(result) : Created($"/api/pings/{result.Data!.Id}", result);
        }
    }
}