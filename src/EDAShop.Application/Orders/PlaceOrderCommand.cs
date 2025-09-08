using MediatR;

namespace EDAShop.Application.Orders
{
    public sealed record PlaceOrderCommand(Guid CustomerId, decimal TotalAmount) : IRequest<Guid> // returns OrderId
    {
    }
}
