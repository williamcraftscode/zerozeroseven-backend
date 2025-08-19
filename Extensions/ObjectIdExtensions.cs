using MongoDB.Bson;

namespace Backend.Extensions
{
    public static class ObjectIdExtensions
    {
        public static ObjectId ToObjectId(this string id, string paramName = "id")
        {
            if (!ObjectId.TryParse(id, out var objectId)) throw new ArgumentException("Invalid ObjectId format", paramName);
            return objectId;
        }
    }

}