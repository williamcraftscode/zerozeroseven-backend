using Backend.Entities;
using MongoDB.Bson;

namespace Backend.Abstract
{
    public interface IPingRepository
    {
        Task<List<Ping>> GetAllPingsAsync();
        Task<List<Ping>> GetLatestPingsAsync(int count);
        Task<List<Ping>> GetPingsForUserAsync(string userId);

        Task CreateIndexesAsync();
        Task<Ping> CreatePingAsync(Ping ping);
        Task<Ping?> CreateResponsePingAsync(ObjectId parentPingId, ResponsePing ping);
    }
}