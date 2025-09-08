namespace EDAShop.Api.Contracts.Orders
{
    public sealed record CreateOrderRequest(Guid CustomerId, decimal TotalAmount);
}
