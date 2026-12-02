using Basket.API.Domain.Models;
using Basket.API.Infrastructure.Cache.Redis;
using Catalog.API.Protos;
using Grpc.Core;
using Microsoft.Extensions.Options;
using StackExchange.Redis;
using System.Text.Json;

namespace Basket.API.Infrastructure.Grpc
{
    public class CatalogGrpcClientService(
        IConnectionMultiplexer multiplexer,
        CatalogService.CatalogServiceClient catalogClient,
        IOptions<TtlOptions> options) : ICatalogClientService
    {
        private readonly IDatabase _db = multiplexer.GetDatabase();

        public async Task<ProductSnapshot?> GetProductAsync(Guid productId, CancellationToken ct)
        {
            var key = $"product:{productId}";

            var productCached = await _db.StringGetAsync(key);

            if (productCached.HasValue)
                return JsonSerializer.Deserialize<ProductSnapshot>(productCached.ToString());

            try
            {
                var productResponse = await catalogClient.GetProductAsync(
                    new GetProductRequest { ProductId = productId.ToString() },
                    deadline: DateTime.UtcNow.AddSeconds(5),
                    cancellationToken: ct);

                var product = new ProductSnapshot(
                    Guid.Parse(productResponse.ProductId),
                    productResponse.Name,
                    productResponse.Description,
                    decimal.Parse(productResponse.Price));

                await _db.StringSetAsync(
                    key,
                    JsonSerializer.Serialize(product),
                    TimeSpan.FromMinutes(options.Value.CatalogCacheTtlMinutes));

                return product;
            }
            catch (RpcException ex) when (ex.StatusCode == StatusCode.NotFound)
            {
                return null;
            }
            
        }
    }
}
