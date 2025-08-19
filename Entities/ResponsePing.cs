using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Backend.Entities
{
    public class ResponsePing : Core
    {
        [BsonElement("userId")]
        public ObjectId? UserId { get; set; }

        [BsonElement("latitude")]
        public decimal Latitude { get; set; }

        [BsonElement("longitude")]
        public decimal Longitude { get; set; }

        [BsonElement("message")]
        public string? Message { get; set; }
    }
}