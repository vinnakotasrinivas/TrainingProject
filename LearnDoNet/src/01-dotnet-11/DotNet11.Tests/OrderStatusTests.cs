using DotNet11.Core.Orders;

namespace DotNet11.Tests;

public class OrderStatusTests
{
    [Fact]
    public void Describe_CoversEveryDirectStatus()
    {
        Assert.Equal("draft", OrderStatusText.Describe(new Draft()));
        Assert.Equal("shipped (1Z999)", OrderStatusText.Describe(new Shipped("1Z999")));
        Assert.Equal("cancelled: customer", OrderStatusText.Describe(new Cancelled("customer")));
    }
}
