using FlowerShop.BL.Interfaces;
using FlowerShop.BL.Services;
using Microsoft.Extensions.DependencyInjection;

namespace FlowerShop.BL
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBusinessLayer(this IServiceCollection services)
        {
            services.AddSingleton<IFlowerCrudService, FlowerCrudService>();
            services.AddSingleton<ISellFlower, SellFlower>();

            return services;
        }
    }
}
