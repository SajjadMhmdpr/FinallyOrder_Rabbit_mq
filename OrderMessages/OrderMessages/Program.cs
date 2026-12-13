//-----------direct exchange--------------
using Newtonsoft.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using Utils;

Console.WriteLine("************* finally order *************");


var queueName = "order_direct";

var notifExchangeName = "notif_exchange_direct";
var fanoutExchangeName = "sms_email_exchange_fanout";

Console.WriteLine("Enter PhoneNumber : ");
var phone = Console.ReadLine();
Console.WriteLine("Enter Email : ");
var email = Console.ReadLine();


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
await channel.QueueBindAsync(queueName, notifExchangeName, queueName);

await channel.ExchangeDeclareAsync(fanoutExchangeName, ExchangeType.Fanout, true);


if (phone != null && email != null)
{
    var order = new Order { Email = email, PhoneNumber = phone, Items = new List<int> { 1, 2, 3 } ,Name="sajjad"};
    var json = JsonConvert.SerializeObject(order);
    var body = Encoding.UTF8.GetBytes(json);

    bool flag = true;

    do
    {
        await channel.BasicPublishAsync(notifExchangeName, queueName, body);

        await channel.BasicPublishAsync(fanoutExchangeName, "", body);

        Console.WriteLine("to continue enter y : ");
        var key = Console.ReadLine();
        if (key != "y")
            flag = false;
    }
    while (flag);

}

Console.WriteLine("program is end ... :)");
Console.ReadKey();
