using Basket.API.Domain.Models;

namespace Basket.API.Infrastructure.Cache
{
    public interface IBasketRepository
    {
        Task<BasketModel?> GetBasketAsync(string userId, CancellationToken ct = default);
        Task<BasketModel> SaveBasketAsync(BasketModel basket, CancellationToken ct = default);
    }
}
