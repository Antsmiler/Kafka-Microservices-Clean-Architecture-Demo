using Xunit;
using Google.Protobuf;
using System;
using System.IO;

public class ProtobufContractTests
{
    [Fact]
    public void OrderPlaced_Schema_Compatible()
    {
        // Simulate schema compatibility test
        var orderPlaced = new contracts.OrderPlaced
        {
            OrderId = "order-1",
            CustomerId = "customer-1",
            CreatedAt = DateTime.UtcNow.ToString("o")
        };
        orderPlaced.Items.Add(new contracts.OrderItem { ProductId = "prod-1", Quantity = 2 });

        using var ms = new MemoryStream();
        orderPlaced.WriteTo(ms);
        ms.Position = 0;
        var deserialized = contracts.OrderPlaced.Parser.ParseFrom(ms);
        Assert.Equal(orderPlaced.OrderId, deserialized.OrderId);
        Assert.Equal(orderPlaced.CustomerId, deserialized.CustomerId);
        Assert.Equal(orderPlaced.Items.Count, deserialized.Items.Count);
    }
}
