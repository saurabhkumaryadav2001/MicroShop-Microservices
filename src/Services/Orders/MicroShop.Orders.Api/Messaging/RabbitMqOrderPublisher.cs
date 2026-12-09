using System.Text;
using System.Text.Json;
using MicroShop.Contracts;
using RabbitMQ.Client;
namespace MicroShop.Orders.Api.Messaging;
public sealed class RabbitMqOrderPublisher(IConfiguration configuration, ILogger<RabbitMqOrderPublisher> logger)
{
    private readonly string _host = configuration["RabbitMq:Host"] ?? "localhost";
    private readonly string _user = configuration["RabbitMq:Username"] ?? "guest";
    private readonly string _password = configuration["RabbitMq:Password"] ?? "guest";
    public Task PublishAsync(OrderCreated message, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var factory = new ConnectionFactory
        {
            HostName = _host, UserName = _user, Password = _password,
            AutomaticRecoveryEnabled = true
        };
        using var connection = factory.CreateConnection();
        using var channel = connection.CreateModel();
        channel.ExchangeDeclare("microshop.events", ExchangeType.Topic, durable: true);
        var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));
        var properties = channel.CreateBasicProperties();
        properties.Persistent = true;
        properties.ContentType = "application/json";
        channel.BasicPublish("microshop.events", "orders.created", properties, body);
        logger.LogInformation("Published OrderCreated event for {OrderId}", message.OrderId);
        return Task.CompletedTask;
    }
}
