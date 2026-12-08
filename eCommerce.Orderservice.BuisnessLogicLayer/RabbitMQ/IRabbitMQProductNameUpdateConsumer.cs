namespace eCommerce.Orderservice.BuisnessLogicLayer.RabbitMQ
{
    public interface IRabbitMQProductNameUpdateConsumer
    {
        Task Consume();
        ValueTask DisposeAsync();
    }
}
