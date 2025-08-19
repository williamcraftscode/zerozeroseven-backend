using AspNetCore.Identity.Mongo.Model;

namespace Backend.Entities
{
    /// <summary>
    /// Extended Identity Roles for Secret Agents with MongoDB
    /// </summary>
    public class ApplicationRole : MongoRole
    {
        public bool CanAccessClassified { get; set; } = false;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}