using Xunit;
using Testcontainers.Kafka;
using Confluent.Kafka;
using System.Threading.Tasks;

public class OrderKafkaIntegrationTests
{
    [Fact]
    public async Task KafkaProducerConsumer_WritesAndReadsOrderEvent()
    {
        await using var kafka = new KafkaBuilder().Build();
        await kafka.StartAsync();

        var config = new ProducerConfig { BootstrapServers = kafka.GetBootstrapAddress() };
        var consumerConfig = new ConsumerConfig
        {
            BootstrapServers = kafka.GetBootstrapAddress(),
            GroupId = "test-group",
            AutoOffsetReset = AutoOffsetReset.Earliest
        };

        var topic = "orders-test";
        var testKey = "order-1";
        var testValue = "test-event";

        using var producer = new ProducerBuilder<string, string>(config).Build();
        await producer.ProduceAsync(topic, new Message<string, string> { Key = testKey, Value = testValue });

        using var consumer = new ConsumerBuilder<string, string>(consumerConfig).Build();
        consumer.Subscribe(topic);
        var result = consumer.Consume(TimeSpan.FromSeconds(10));

        Assert.NotNull(result);
        Assert.Equal(testKey, result.Message.Key);
        Assert.Equal(testValue, result.Message.Value);
    }
}
