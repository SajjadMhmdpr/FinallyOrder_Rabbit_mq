using Newtonsoft.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Runtime.InteropServices;
using System.Text;
using Utils;


Console.WriteLine("************* notif *************");


var queueName = "order_direct";

var notifExchangeName = "notif_exchange_direct";


var connectionFactory = new ConnectionFactory()
{
    HostName = "localhost",
    UserName = "admin",
    Password = "123456",
};
var connection = await connectionFactory.CreateConnectionAsync();
var channel = await connection.CreateChannelAsync();

await channel.ExchangeDeclareAsync(notifExchangeName, ExchangeType.Direct, true);
await channel.QueueDeclareAsync(queueName, true, false, false, null);


var consumer = new AsyncEventingBasicConsumer(channel);
consumer.ReceivedAsync += async (sender, e) =>
{
    var jsonStr = Encoding.UTF8.GetString(e.Body.ToArray());
    var order = JsonConvert.DeserializeObject<Order>(jsonStr);

    if (order != null)
    {
        Console.WriteLine("notif for : " + order.Name );
        await channel.BasicAckAsync(e.DeliveryTag, false);
    }
};


await channel.BasicConsumeAsync(queueName, false, consumer);

Console.ReadKey();
