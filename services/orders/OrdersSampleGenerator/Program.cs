using System;
using System.Threading.Tasks;
using Confluent.Kafka;
using Google.Protobuf;
// using contracts; // Reference generated protobuf classes

class Program
{
    static async Task Main(string[] args)
    {
        var config = new ProducerConfig { BootstrapServers = "kafka:9092" };
        var topic = "orders";

        using var producer = new ProducerBuilder<string, byte[]>(config).Build();

        for (int i = 1; i <= 10; i++)
        {
            // Replace with actual protobuf event
            var orderId = $"order-{i}";
            var customerId = $"customer-{i}";
            var createdAt = DateTime.UtcNow.ToString("o");
            // var orderPlaced = new OrderPlaced { OrderId = orderId, CustomerId = customerId, CreatedAt = createdAt };
            // orderPlaced.Items.Add(new OrderItem { ProductId = "prod-1", Quantity = 2 });
            // var payload = orderPlaced.ToByteArray();
            var payload = System.Text.Encoding.UTF8.GetBytes($"{{'orderId':'{orderId}','customerId':'{customerId}','createdAt':'{createdAt}'}}");

            await producer.ProduceAsync(topic, new Message<string, byte[]> { Key = orderId, Value = payload });
            Console.WriteLine($"Produced sample order event: {orderId}");
        }
    }
}
