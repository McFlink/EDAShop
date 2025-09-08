using EDASshop.Domain.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EDAShop.Application.Orders
{
    public sealed class SendEmailOnOrderPlaced
    {
        public Task Handle(OrderPlacedDomainEvent e, CancellationToken ct)
        {
            // Logic to send email
            Console.WriteLine($"Sending email for OrderId: {e.OrderId}, CustomerId: {e.CustomerId}, TotalAmount: {e.TotalAmount}");
            return Task.CompletedTask;
        }
    }
}
