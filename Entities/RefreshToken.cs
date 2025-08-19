using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Backend.Models
{
    public class RefreshToken
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("userId")]
        public required string UserId { get; set; } = string.Empty;

        [BsonElement("token")]
        public required string Token { get; set; } = string.Empty;

        [BsonElement("expiresAt")]
        public required DateTime ExpiresAt { get; set; }

        [BsonElement("isRevoked")]
        public bool IsRevoked { get; set; } = false;

        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [BsonElement("revokedAt")]
        public DateTime? RevokedAt { get; set; }

        [BsonIgnore]
        public bool IsActive => !IsRevoked && DateTime.UtcNow < ExpiresAt;
    }


}
