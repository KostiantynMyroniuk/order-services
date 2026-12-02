using Basket.API.Domain.Models;

namespace Basket.API.Infrastructure.Grpc
{
    public interface ICatalogClientService
    {
        Task<ProductSnapshot?> GetProductAsync(Guid productId, CancellationToken ct); 
    }
}
