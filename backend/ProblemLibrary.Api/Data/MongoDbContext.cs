using MongoDB.Driver;
using ProblemLibrary.Api.Models;

namespace ProblemLibrary.Api.Data
{
    public class MongoDbContext
    {
        public IMongoCollection<Problem> Problems { get; }

        public MongoDbContext(IMongoDatabase database)
        {
            Problems = database.GetCollection<Problem>("Problems");
        }
    }
}
