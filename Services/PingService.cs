using AutoMapper;
using Backend.Abstract;
using Backend.DTOs;
using Backend.Entities;
using Backend.Extensions;

namespace Backend.Services
{
    public class PingService : IPingService
    {
        private readonly IPingRepository _pingRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<IPingService> _logger;

        public PingService(IPingRepository pingRepository, ILogger<IPingService> logger, IMapper mapper)
        {
            _pingRepository = pingRepository ?? throw new ArgumentNullException(nameof(pingRepository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public async Task<Result<List<PingResponseDTO>>> GetPingsAsync(string userId, bool isAdmin)
        {
            var pings = isAdmin ? await _pingRepository.GetAllPingsAsync() : await _pingRepository.GetPingsForUserAsync(userId);

            var responseDTO = _mapper.Map<List<PingResponseDTO>>(pings);
            var message = isAdmin ? $"Retrieved {responseDTO.Count} pings for all agents" : $"Retrieved {responseDTO.Count} pings for agent {userId}";

            return Result<List<PingResponseDTO>>.Success(responseDTO, message);
        }

        public async Task<Result<List<PingResponseDTO>>> GetLatestPingsAsync()
        {
            var pings = await _pingRepository.GetLatestPingsAsync(3);
            var responseDTO = _mapper.Map<List<PingResponseDTO>>(pings);

            return Result<List<PingResponseDTO>>.Success(responseDTO, $"Retrieved latest 3 pings");
        }

        /// <summary>
        /// Create a new ping for an agent
        /// </summary>
        public async Task<Result<PingResponseDTO>> CreatePingAsync(CreatePingDTO dto)
        {
            // Generate random coordinates if not provided (they're optional)
            dto.Latitude = dto.Latitude ?? GenerateRandomLatitude();
            dto.Longitude = dto.Longitude ?? GenerateRandomLongitude();

            var entity = _mapper.Map<Ping>(dto);

            var createdPing = await _pingRepository.CreatePingAsync(entity);
            var responseDTO = _mapper.Map<PingResponseDTO>(createdPing);

            return Result<PingResponseDTO>.Success(responseDTO, "Ping created successfully");
        }

        public async Task<Result<PingResponseDTO>> CreateResponsePingAsync(string parentPingId, CreateResponsePingDTO dto)
        {
            var parentObjectId = parentPingId.ToObjectId(nameof(parentPingId));

            dto.Latitude = dto.Latitude ?? GenerateRandomLatitude();
            dto.Longitude = dto.Longitude ?? GenerateRandomLongitude();

            var entity = _mapper.Map<ResponsePing>(dto);
            var createdPing = await _pingRepository.CreateResponsePingAsync(parentObjectId, entity);

            if (createdPing == null) return Result<PingResponseDTO>.Error("Parent ping not found");

            var responseDto = _mapper.Map<PingResponseDTO>(createdPing);
            return Result<PingResponseDTO>.Success(responseDto, "Response ping created successfully");
        }

        private decimal GenerateRandomLatitude()
        {
            return (decimal)(Random.Shared.NextDouble() * 180 - 90);
        }

        private decimal GenerateRandomLongitude()
        {
            return (decimal)(Random.Shared.NextDouble() * 360 - 180);
        }
    }
}