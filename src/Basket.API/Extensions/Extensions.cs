using Asp.Versioning;
using Basket.API.Behaviors;
using Basket.API.ExceptionHandlers;
using Basket.API.Infrastructure.Grpc;
using Catalog.API.Protos;
using FluentValidation;
using Shared.Extensions;
using Shared.Services;

namespace Basket.API.Extensions
{
    public static class Extensions
    {
        public static void AddServices(this IHostApplicationBuilder builder)
        {
            builder.Services.AddExceptionHandler<GlobalExceptionsHandler>();
            builder.Services.AddProblemDetails();

            builder.Services.AddValidatorsFromAssembly(typeof(Extensions).Assembly);

            builder.Services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(typeof(Extensions).Assembly);

                cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
            });
        }

        public static void AddGrpcServices(this IHostApplicationBuilder builder)
        {
            builder.Services.AddGrpcClient<CatalogService.CatalogServiceClient>(options =>
            {
                options.Address = new Uri(builder.Configuration["GrpcSettings:CatalogApi"] ?? 
                    throw new InvalidOperationException("Address string 'CatalogApi' is not configured."));
            });


            builder.Services.AddScoped<ICatalogClientService, CatalogGrpcClientService>();
        }

        public static void AddIdentityConfigurations(this IHostApplicationBuilder builder)
        {
            builder.Services.AddHttpContextAccessor();

            builder.AddDefaultAuthentication();

            builder.Services.AddScoped<IIdentityProvider, IdentityProvider>();
        }

        public static void AddApiVersioning(this IHostApplicationBuilder builder)
        {
            builder.Services.AddApiVersioning(o =>
            {
                o.DefaultApiVersion = new ApiVersion(1, 0);
                o.AssumeDefaultVersionWhenUnspecified = true;
                o.ReportApiVersions = true;
                o.ApiVersionReader = new UrlSegmentApiVersionReader();
            })
            .AddApiExplorer(o => 
            {
                o.SubstituteApiVersionInUrl = true;
                o.GroupNameFormat = "'v'VVV";
            });
        }
    }
}
