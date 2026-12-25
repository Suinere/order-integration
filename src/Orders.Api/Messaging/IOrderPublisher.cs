using Orders.Core;

namespace Orders.Api.Messaging;

public interface IOrderPublisher
{
    Task PublishOrderCreatedAsync(OrderCreatedMessage message);
}