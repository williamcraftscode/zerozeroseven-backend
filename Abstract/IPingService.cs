using Backend.DTOs;

namespace Backend.Abstract
{
    public interface IPingService
    {

        Task<Result<List<PingResponseDTO>>> GetPingsAsync(string userId, bool isAdmin);
        Task<Result<List<PingResponseDTO>>> GetLatestPingsAsync();

        Task<Result<PingResponseDTO>> CreatePingAsync(CreatePingDTO request);
        Task<Result<PingResponseDTO>> CreateResponsePingAsync(string parentPingId, CreateResponsePingDTO request);
    }
}