namespace Backend.DTOs
{
    public class CreatePingDTO
    {
        public string? UserId { get; set; }
        public string? Message { get; set; } = string.Empty;
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
    }
}
