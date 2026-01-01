using MassTransit;
using ModularAsyncApp.Contracts;

namespace ModularAsyncApp.Billing.Consumers;

public class OrderSubmittedConsumer : IConsumer<OrderSubmitted>
{
    public Task Consume(ConsumeContext<OrderSubmitted> context)
    {
        ArgumentNullException.ThrowIfNull(context);

        OrderSubmitted message = context.Message;

        // Simulate billing work (store invoice, charge card, etc.)
        Console.WriteLine($"[Billing] Received OrderSubmitted: {message.OrderId}, Amount={message.Amount}");

        return Task.CompletedTask;
    }
}
