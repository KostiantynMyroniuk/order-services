using StackExchange.Redis;

namespace Basket.API.Infrastructure.Cache.Redis
{
    public static class RedisExtensions
    {
        public static IServiceCollection AddRedis(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddOptions<TtlOptions>()
                .BindConfiguration(TtlOptions.Section)
                .ValidateOnStart();

            services.AddSingleton<IConnectionMultiplexer>(
                ConnectionMultiplexer.Connect(configuration.GetConnectionString("Redis") 
                    ?? throw new InvalidOperationException("Connection string 'Cache' is not configured.")));

            services.AddScoped<IBasketRepository, RedisBasketRepository>();

            return services;
        }
    }
}
