using DotNet11.Core.Orders;

namespace DotNet11.Tests;

public class OrderLifecycleTests
{
    [Fact]
    public void Cancel_SubmittedOrder_BecomesCancelled()
    {
        CancelOutcome outcome = OrderLifecycle.Cancel(new Submitted(DateTimeOffset.UtcNow), "  customer asked  ");

        Assert.Equal("customer asked", outcome switch
        {
            Cancelled cancelled => cancelled.Reason,
            OrderError error => error.Message,
        });
    }

    [Fact]
    public void Cancel_CancelledOrder_IsRejected()
    {
        CancelOutcome outcome = OrderLifecycle.Cancel(new Cancelled("customer asked"), "again");

        OrderError error = outcome switch
        {
            OrderError found => found,
            Cancelled => throw new InvalidOperationException("Expected an error."),
        };
        Assert.Equal("cancelled", error.Code);
        Assert.Equal("The order is already cancelled.", error.Message);
    }

    [Fact]
    public void Cancel_ShippedOrder_IsRejected()
    {
        CancelOutcome outcome = OrderLifecycle.Cancel(new Shipped("1Z999"), "too late");

        string code = outcome switch
        {
            OrderError error => error.Code,
            Cancelled => "cancelled",
        };
        Assert.Equal("shipped", code);
    }

    [Fact]
    public void Cancel_BlankReason_IsRejected()
    {
        CancelOutcome outcome = OrderLifecycle.Cancel(new Draft(), " ");

        string code = outcome switch
        {
            OrderError error => error.Code,
            Cancelled => "cancelled",
        };
        Assert.Equal("reason", code);
    }

    [Fact]
    public void Ship_SubmittedOrder_BecomesShipped()
    {
        ShipOutcome outcome = OrderLifecycle.Ship(new Submitted(DateTimeOffset.UtcNow), "  1Z999  ");

        Assert.Equal("1Z999", outcome switch
        {
            Shipped shipped => shipped.TrackingNumber,
            OrderError error => error.Message,
        });
    }

    [Fact]
    public void Ship_CancelledOrder_IsRejected()
    {
        ShipOutcome outcome = OrderLifecycle.Ship(new Cancelled("customer asked"), "1Z999");

        string code = outcome switch
        {
            OrderError error => error.Code,
            Shipped => "shipped",
        };
        Assert.Equal("cancelled", code);
    }

    [Fact]
    public void Ship_ShippedOrder_IsRejected()
    {
        ShipOutcome outcome = OrderLifecycle.Ship(new Shipped("1Z999"), "1Z000");

        string code = outcome switch
        {
            OrderError error => error.Code,
            Shipped => "accepted",
        };
        Assert.Equal("shipped", code);
    }

    [Fact]
    public void Ship_BlankTrackingNumber_IsRejected()
    {
        ShipOutcome outcome = OrderLifecycle.Ship(new Draft(), " ");

        string code = outcome switch
        {
            OrderError error => error.Code,
            Shipped => "shipped",
        };
        Assert.Equal("tracking", code);
    }
}
