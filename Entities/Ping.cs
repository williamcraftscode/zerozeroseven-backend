using MongoDB.Bson.Serialization.Attributes;

namespace Backend.Entities
{
    public class Ping : Core
    {
        [BsonElement("userId")]
        public required string UserId { get; set; } = string.Empty;

        [BsonElement("latitude")]
        public decimal Latitude { get; set; }

        [BsonElement("longitude")]
        public decimal Longitude { get; set; }

        [BsonElement("message")]
        public string? Message { get; set; }

        [BsonElement("responsePings")]
        public List<ResponsePing> ResponsePings { get; set; } = new List<ResponsePing>();
    }
}