using EDAShop.Api.Contracts.Orders;
using EDAShop.Application.Orders;
using MediatR;

namespace EDAShop.Api.Endpoints
{
    public static class OrderEndpoints
    {
        public static IEndpointRouteBuilder MapOrderEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/orders")
                .WithTags("Orders");

            group.MapPost("/", async (CreateOrderRequest req, ISender sender, CancellationToken ct) =>
            {
                var orderId = await sender.Send(new PlaceOrderCommand(req.CustomerId, req.TotalAmount), ct);
                return TypedResults.Created($"/orders/{orderId}", new { orderId });
            })
            .WithName("Createroder")
            .WithSummary("Creates a new order (demo)")
            .WithOpenApi();

            return app;
        }
    }
}
