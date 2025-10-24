namespace VeniceOrders.Domain.Interfaces;

public interface IMessagePublisher
{
    Task PublishAsync<T>(string queueName, T message);
}

