namespace Backend.DTOs
{
    public class PingResponseDTO
    {
        public string Id { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public string? Message { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<PingResponseDTO> ResponsePings { get; set; } = new List<PingResponseDTO>();
    }
}