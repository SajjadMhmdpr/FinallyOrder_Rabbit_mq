using Newtonsoft.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Runtime.InteropServices;
using System.Text;
using Utils;

Console.WriteLine("************* sms *************");


var queueName = "order_fanout_sms";
var fanoutExchangeName = "sms_email_exchange_fanout";


var connectionFactory = new ConnectionFactory()
{
    HostName = "localhost",
    UserName = "admin",
    Password = "123456",
};
var connection = await connectionFactory.CreateConnectionAsync();
var channel = await connection.CreateChannelAsync();

await channel.ExchangeDeclareAsync(fanoutExchangeName, ExchangeType.Fanout, true);

await channel.QueueDeclareAsync(queueName, true, false, false, null);

await channel.QueueBindAsync(queueName, fanoutExchangeName, "");


var consumer = new AsyncEventingBasicConsumer(channel);
consumer.ReceivedAsync += async (sender, e) =>
{
    var jsonStr = Encoding.UTF8.GetString(e.Body.ToArray());
    var order = JsonConvert.DeserializeObject<Order>(jsonStr);

    if (order != null)
    {
        Console.WriteLine("phone number : " + order.PhoneNumber + " , " + string.Join(", ", order.Items));
        await channel.BasicAckAsync(e.DeliveryTag, false);
    }
};


await channel.BasicConsumeAsync(queueName, false, consumer);

Console.ReadKey();
