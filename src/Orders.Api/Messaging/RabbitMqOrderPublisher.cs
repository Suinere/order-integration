using System.Text.Json;
using Orders.Core;
using RabbitMQ.Client;

namespace Orders.Api.Messaging;

public class RabbitMqOrderPublisher : IOrderPublisher
{
    private readonly IConfiguration _config;
    private readonly SemaphoreSlim _lock = new(1, 1);
    private IConnection? _connection;

    public RabbitMqOrderPublisher(IConfiguration config) => _config = config;

    private async Task<IConnection> GetConnectionAsync()
    {
        if (_connection is { IsOpen: true }) return _connection;

        await _lock.WaitAsync();
        try
        {
            if (_connection is { IsOpen: true }) return _connection;

            var factory = new ConnectionFactory
            {
                HostName = _config["RabbitMq:Host"] ?? "localhost",
                UserName = _config["RabbitMq:User"] ?? "guest",
                Password = _config["RabbitMq:Password"] ?? "guest"
            };
            _connection = await factory.CreateConnectionAsync();
            return _connection;
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task PublishOrderCreatedAsync(OrderCreatedMessage message)
    {
        var connection = await GetConnectionAsync();
        await using var channel = await connection.CreateChannelAsync();

        await channel.QueueDeclareAsync(
            queue: QueueNames.OrderCreated,
            durable: true,
            exclusive: false,
            autoDelete: false);

        var body = JsonSerializer.SerializeToUtf8Bytes(message);
        var props = new BasicProperties { Persistent = true };

        await channel.BasicPublishAsync(
            exchange: "",
            routingKey: QueueNames.OrderCreated,
            mandatory: false,
            basicProperties: props,
            body: body);
    }
}