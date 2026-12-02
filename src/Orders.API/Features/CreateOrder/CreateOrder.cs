using Grpc.Core;
using MassTransit;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Orders.API.Infrastructure.Grpc;
using Orders.API.Infrastructure.Persistence;
using Orders.API.Domain.Models;
using Shared.Events;
using Shared.Models;

namespace Orders.API.Features.CreateOrder
{
    public record CreateOrderCommand(
        Guid RequestId,
        string UserId,
        string UserEmail,
        Address Address,
        List<OrderItemRequest> Items) : IRequest<Result<Guid>>;

    public sealed record OrderItemRequest(Guid ProductId, int Quantity);

    public class CreateOrderCommandHandler(
        OrdersDbContext context,
        ICatalogClientService catalogClientService,
        IPublishEndpoint publishEndpoint,
        ILogger<CreateOrderCommandHandler> logger) : IRequestHandler<CreateOrderCommand, Result<Guid>>
    {
        public async Task<Result<Guid>> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            var existingOrder = await context.Orders
                .AsNoTracking()
                .FirstOrDefaultAsync(o => o.RequestId == request.RequestId, cancellationToken);

            if (existingOrder is not null)
            {
                logger.LogInformation(
                        "Order {OrderId} already exists for RequestId {RequestId}.",
                        existingOrder.Id,
                        request.RequestId);

                return Result<Guid>.Success(existingOrder.Id);
            }

            //Vaidate products from catalog

            IEnumerable<CatalogItem> confirmedProducts;

            try
            {
                confirmedProducts = await catalogClientService.GetProductsByIds(request.Items.Select(i => i.ProductId), cancellationToken);
            }
            catch (RpcException ex)
            {
                logger.LogError(ex, "Error occurred while fetching products from catalog service.");
                return Result<Guid>.Fail(
                    StatusCodes.Status404NotFound,
                    ex.Status.Detail);
            }

            var confirmedProductsDictionary = confirmedProducts.ToDictionary(p => p.ProductId, p => p);

            var order = new Order(request.RequestId, request.UserId, request.Address);

            foreach (var i in request.Items)
            {
                var confirmedProduct = confirmedProductsDictionary[i.ProductId];
                order.AddOrderItem(i.ProductId, order.Id, confirmedProduct.ProductName, confirmedProduct.Price, i.Quantity);
            }

            context.Orders.Add(order);

            try
            {
                await publishEndpoint.Publish(new OrderCreatedEvent(
                    order.Id,
                    order.UserId,
                    request.UserEmail,
                    new OrderAddress(
                        order.Address.City,
                        order.Address.Street,
                        order.Address.Country,
                        order.Address.ZipCode)));

                await context.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex) when (IsRequestIdConflict(ex))
            {
                context.ChangeTracker.Clear();

                var existingOrderCatched = await context.Orders
                    .AsNoTracking()
                    .FirstOrDefaultAsync(o => o.RequestId == request.RequestId, cancellationToken);

                if (existingOrderCatched is null)
                {
                    logger.LogError("Unique constraint violation for requestId {RequestId} but no matching order was found.", request.RequestId);

                    return Result<Guid>.Fail(
                        StatusCodes.Status404NotFound, 
                        "Duplicate request detected but original order could not be located.");
                }

                logger.LogInformation(
                        "Order {OrderId} already exists for RequestId {RequestId}.",
                        existingOrderCatched.Id,
                        request.RequestId);

                return Result<Guid>.Success(existingOrderCatched.Id);
            }

            return Result<Guid>.Success(order.Id);
        }

        private static bool IsRequestIdConflict(Exception exception) =>
            exception is DbUpdateException { InnerException: SqlException { Number: 2601 or 2627 } sqlEx };
    }
}
