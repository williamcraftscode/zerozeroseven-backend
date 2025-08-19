using Backend.Abstract;
using Backend.Entities;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Backend.Repositories
{
    public class PingRepository : IPingRepository
    {
        private readonly IMongoCollection<Ping> _pings;

        public PingRepository(IMongoDatabase database)
        {
            _pings = database.GetCollection<Ping>("Pings");
        }

        /// <summary>
        /// Create indexes for optimal ping query performance
        /// (Called during application startup)
        /// </summary>
        public async Task CreateIndexesAsync()
        {
            var indexKeys = Builders<Ping>.IndexKeys;
            var indexes = new[]
            {
                new CreateIndexModel<Ping>(indexKeys.Ascending(p => p.UserId)),
                new CreateIndexModel<Ping>(indexKeys.Descending(p => p.CreatedAt)),
                new CreateIndexModel<Ping>(indexKeys.Ascending(p => p.UserId).Descending(p => p.CreatedAt)),
            };
            await _pings.Indexes.CreateManyAsync(indexes);
            Console.WriteLine($"✅ Created {indexes.Length} indexes for Ping collection");
        }

        public async Task<List<Ping>> GetAllPingsAsync()
        {
            var count = await _pings.CountDocumentsAsync(FilterDefinition<Ping>.Empty);
            var result = await _pings
                .Find(FilterDefinition<Ping>.Empty)
                .SortByDescending(p => p.CreatedAt)
                .ToListAsync();

            return result;
        }

        public async Task<List<Ping>> GetLatestPingsAsync(int count)
        {
            return await _pings
                .Find(FilterDefinition<Ping>.Empty)
                .SortByDescending(p => p.CreatedAt)
                .Limit(count)
                .ToListAsync();
        }

        public async Task<List<Ping>> GetPingsForUserAsync(string userId)
        {
            var filter = Builders<Ping>.Filter.Eq(p => p.UserId, userId);

            return await _pings
                .Find(filter)
                .SortByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<Ping> CreatePingAsync(Ping ping)
        {
            ping.CreatedAt = DateTime.UtcNow;
            ping.UpdatedAt = DateTime.UtcNow;
            
            await _pings.InsertOneAsync(ping);
            return ping;
        }

        public async Task<Ping?> CreateResponsePingAsync(ObjectId parentPingId, ResponsePing responsePing)
        {
            var filter = Builders<Ping>.Filter.Eq(p => p.Id, parentPingId);
            var update = Builders<Ping>.Update.Push(p => p.ResponsePings, responsePing);

            var options = new FindOneAndUpdateOptions<Ping>
            {
                ReturnDocument = ReturnDocument.After
            };

            var updatedPing = await _pings.FindOneAndUpdateAsync(filter, update, options);
            return updatedPing;
        }
    }
}