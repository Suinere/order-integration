namespace Orders.Core;

public record OrderCreatedMessage(Guid OrderId, string CustomerName, decimal Amount, string Currency);

public static class QueueNames
{
    public const string OrderCreated = "orders.created";
}