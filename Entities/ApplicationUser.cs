using AspNetCore.Identity.Mongo.Model;

namespace Backend.Entities
{
    /// <summary>
    /// Extended Identity User for Secret Agents with MongoDB
    /// </summary>
    public class ApplicationUser : MongoUser
    {
        public string? AgentCode { get; set; }
        public string? FullName { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}