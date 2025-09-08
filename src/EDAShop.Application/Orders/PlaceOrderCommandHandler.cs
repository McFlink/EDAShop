using EDASshop.Domain.Orders;
using MediatR;

namespace EDAShop.Application.Orders
{
    public sealed class PlaceOrderCommandHandler : IRequestHandler<PlaceOrderCommand, Guid>
    {
        private readonly IPublisher _publisher;

        public PlaceOrderCommandHandler(IPublisher publisher) => _publisher = publisher; // Dependency Injection in constructor

        public async Task<Guid> Handle(PlaceOrderCommand request, CancellationToken ct)
        {
            Guid orderId = Guid.NewGuid();

            await _publisher.Publish(
                new OrderPlacedDomainEvent(orderId, request.CustomerId, request.TotalAmount), ct);

            return orderId;
        }
    }
}
