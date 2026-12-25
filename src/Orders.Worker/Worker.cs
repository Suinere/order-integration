using System.Text.Json;
using Orders.Core;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Orders.Worker;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IConfiguration _config;

    public Worker(ILogger<Worker> logger, IConfiguration config)
    {
        _logger = logger;
        _config = config;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var factory = new ConnectionFactory
        {
            HostName = _config["RabbitMq:Host"] ?? "localhost",
            UserName = _config["RabbitMq:User"] ?? "guest",
            Password = _config["RabbitMq:Password"] ?? "guest"
        };

        await using var connection = await factory.CreateConnectionAsync(stoppingToken);
        await using var channel = await connection.CreateChannelAsync(cancellationToken: stoppingToken);

        await channel.QueueDeclareAsync(
            queue: QueueNames.OrderCreated,
            durable: true,
            exclusive: false,
            autoDelete: false,
            cancellationToken: stoppingToken);

        await channel.BasicQosAsync(0, 1, false, stoppingToken);

        var consumer = new AsyncEventingBasicConsumer(channel);
        consumer.ReceivedAsync += async (_, ea) =>
        {
            var message = JsonSerializer.Deserialize<OrderCreatedMessage>(ea.Body.Span);
            _logger.LogInformation("Sipariş alındı: {OrderId} - {Customer} - {Amount} {Currency}",
                message?.OrderId, message?.CustomerName, message?.Amount, message?.Currency);

            await channel.BasicAckAsync(ea.DeliveryTag, false);
        };

        await channel.BasicConsumeAsync(QueueNames.OrderCreated, autoAck: false, consumer, stoppingToken);

        _logger.LogInformation("Worker kuyruğu dinliyor...");
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }
}