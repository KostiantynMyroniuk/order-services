namespace Basket.API.Infrastructure.Cache.Redis
{
    public class TtlOptions
    {
        public const string Section = "Ttl";
        public required int BasketTtlDays { get; set; }
        public required int CatalogCacheTtlMinutes { get; set; }
    }
}
