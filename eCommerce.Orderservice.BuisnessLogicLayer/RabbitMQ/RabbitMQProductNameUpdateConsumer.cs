using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

namespace eCommerce.Orderservice.BuisnessLogicLayer.RabbitMQ
{
    public class RabbitMQProductNameUpdateConsumer : IRabbitMQProductNameUpdateConsumer,IAsyncDisposable
    {
        private readonly IConfiguration _configuration;
        private IConnection connection;
        private IChannel channel;
        private AsyncEventingBasicConsumer consumer;
        private readonly AsyncEventHandler<BasicDeliverEventArgs> eventHandler;
        private readonly string queueName;

        public RabbitMQProductNameUpdateConsumer(IConfiguration configuration)
        {
            _configuration = configuration;
            queueName = "orders.product.update.name.queue";
            eventHandler = async (sender, args) =>
            {
                byte[] bytes = args.Body.ToArray();
                string message = Encoding.UTF8.GetString(bytes);
                Console.WriteLine(message);
            };
        }

        private async Task Init(CancellationToken ct = default)
        {
            string hostName = _configuration["RabbitMQ_HostName"]!;
            string userName = _configuration["RabbitMQ_UserName"]!;
            string password = _configuration["RabbitMQ_Password"]!;
            string port = _configuration["RabbitMQ_Port"]!;
            ConnectionFactory connectionFactory = new ConnectionFactory()
            {
                HostName = hostName,
                UserName = userName,
                Password = password,
                Port = Convert.ToInt32(port)
            };

            connection = await connectionFactory.CreateConnectionAsync(ct);
            channel = await connection.CreateChannelAsync(cancellationToken: ct);
            var exchangeName = _configuration["RabbitMQ_exchangeName"];
            var routingKey = "product.update.name";
            var bindingName = "orders.product.update.name.binding";

            await channel.QueueDeclareAsync(queueName, true, false, false, null, cancellationToken: ct);
            await channel.QueueBindAsync(queueName, exchangeName, routingKey, cancellationToken: ct);

        }
        public async Task Consume()
        {
            await Init();

            consumer = new AsyncEventingBasicConsumer(channel);
            consumer.ReceivedAsync += eventHandler;
            await channel.BasicConsumeAsync(queue: queueName, consumer: consumer, autoAck: true);
        }

        public async ValueTask DisposeAsync()
        {
            await channel.CloseAsync();
            await connection.CloseAsync();
        }
    }
}
