using FlowerShop.DL.Interfaces;
using FlowerShop.Models.Configurations;
using FlowerShop.Models.Dto;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace FlowerShop.DL.Repositories
{
    internal class FlowerMongoRepository : IFlowerRepository
    {
        private readonly ILogger<FlowerMongoRepository> _logger;
        private readonly IMongoCollection<Flower> _flowersCollection;

        public FlowerMongoRepository(
            IOptionsMonitor<MongoDbConfiguration> mongoDbConfiguration,
            ILogger<FlowerMongoRepository> logger)
        {
            _logger = logger;

            var client = new MongoClient(mongoDbConfiguration.CurrentValue.ConnectionString);
            var database = client.GetDatabase(mongoDbConfiguration.CurrentValue.DatabaseName);

            _flowersCollection = database.GetCollection<Flower>($"{nameof(Flower)}s");
        }

        public void AddFlower(Flower flower)
        {
            if (flower == null) return;

            try
            {
                _flowersCollection.InsertOne(flower);
            }
            catch (Exception e)
            {
                _logger.LogError("Error adding flower to the DB:{Message}-{StackTrace}", e.Message, e.StackTrace);
            }
        }

        public bool DeleteFlower(Guid id)
        {
            if (id == Guid.Empty) return false;

            try
            {
                var result = _flowersCollection.DeleteOne(f => f.Id == id);

                if (result.DeletedCount == 0)
                {
                    _logger.LogWarning("No flower found with Id: {Id} to delete.", id);
                    return false;
                }

                return true;
            }
            catch (Exception e)
            {
                _logger.LogError("Error in method {Method}:{Message}-{StackTrace}", nameof(DeleteFlower), e.Message, e.StackTrace);
                return false;
            }
        }

        public List<Flower> GetAllFlowers()
        {
            return _flowersCollection.Find(_ => true).ToList();
        }

        public Flower? GetById(Guid id)
        {
            if (id == Guid.Empty) return default;

            try
            {
                return _flowersCollection.Find(f => f.Id == id).FirstOrDefault();
            }
            catch (Exception e)
            {
                _logger.LogError("Error in method {Method}:{Message}-{StackTrace}", nameof(GetById), e.Message, e.StackTrace);
            }

            return default;
        }

        public Flower? UpdateFlower(Flower flower)
        {
            if (flower == null || flower.Id == Guid.Empty) return default;

            try
            {
                var result = _flowersCollection.ReplaceOne(f => f.Id == flower.Id, flower);

                if (result.MatchedCount == 0)
                {
                    _logger.LogWarning("No flower found with Id: {Id} to update.", flower.Id);
                    return default;
                }

                return flower;
            }
            catch (Exception e)
            {
                _logger.LogError("Error in method {Method}:{Message}-{StackTrace}", nameof(UpdateFlower), e.Message, e.StackTrace);
                return default;
            }
        }
    }
}
