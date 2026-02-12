using FlowerShop.DL.Interfaces;
using FlowerShop.DL.Repositories;
using FlowerShop.Models.Configurations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;

namespace FlowerShop.DL
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddDataLayer(this IServiceCollection services, IConfiguration configs)
        {
            // Mongo driver default Guid representation
            BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));

            services
                .AddConfigurations(configs)
                .AddSingleton<IFlowerRepository, FlowerMongoRepository>()
                .AddSingleton<ICustomerRepository, CustomerLocalRepository>();

            return services;
        }

        private static IServiceCollection AddConfigurations(this IServiceCollection services, IConfiguration configs)
        {
            services.Configure<MongoDbConfiguration>(configs.GetSection(nameof(MongoDbConfiguration)));
            return services;
        }
    }
}
