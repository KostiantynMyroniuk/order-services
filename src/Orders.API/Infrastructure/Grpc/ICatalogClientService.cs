using Orders.API.Domain.Models;

namespace Orders.API.Infrastructure.Grpc
{
    public interface ICatalogClientService
    {
        Task<IEnumerable<CatalogItem>> GetProductsByIds(IEnumerable<Guid> productIds, CancellationToken ct = default);
    }
}
