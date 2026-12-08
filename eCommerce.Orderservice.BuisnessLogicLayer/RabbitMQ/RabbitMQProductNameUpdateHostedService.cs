using Microsoft.Extensions.Hosting;

namespace eCommerce.Orderservice.BuisnessLogicLayer.RabbitMQ;

public class RabbitMQProductNameUpdateHostedService : IHostedService
{
    private readonly IRabbitMQProductNameUpdateConsumer _productNameUpdateConsumer;

    public RabbitMQProductNameUpdateHostedService(IRabbitMQProductNameUpdateConsumer consumer)
    {
        _productNameUpdateConsumer = consumer;
    }


    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await _productNameUpdateConsumer.Consume();
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        await _productNameUpdateConsumer.DisposeAsync();
    }
}
