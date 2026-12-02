using Basket.API.Apis;
using Basket.API.Extensions;
using Basket.API.Infrastructure.Cache.Redis;

var builder = WebApplication.CreateBuilder(args);

builder.AddIdentityConfigurations();

builder.AddServices();

builder.Services.AddRedis(builder.Configuration);

builder.AddGrpcServices();

builder.AddApiVersioning();

var app = builder.Build();

app.UseExceptionHandler();

app.UseAuthentication();
app.UseAuthorization();

app.MapBasketApi();

app.Run();
