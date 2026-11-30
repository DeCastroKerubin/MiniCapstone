using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver.GridFS;

namespace MiniCapstone
{
    internal class DatabaseConnections
    {
        private IMongoClient client;
        private IMongoDatabase database;

        public IMongoCollection<BsonDocument> StaffCollection { get; private set; }
        public IMongoCollection<BsonDocument> ItemsCollection { get; private set; }
        public GridFSBucket GridFSBucket { get; private set; }

        public DatabaseConnections()
        {
            string connectionString = "mongodb+srv://Staff:stafflogin@capstone.pvhlnjd.mongodb.net/";

            client = new MongoClient(connectionString);
            database = client.GetDatabase("LostAndFound");
            StaffCollection = database.GetCollection<BsonDocument>("StaffLogin");
            ItemsCollection = database.GetCollection<BsonDocument>("Items");

            GridFSBucket = new GridFSBucket(database);
        }
    }
}
