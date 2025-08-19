namespace Backend.DTOs
{
    public class CreateResponsePingDTO
    {
        public string? UserId { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public string? Message { get; set; }
    }
}
