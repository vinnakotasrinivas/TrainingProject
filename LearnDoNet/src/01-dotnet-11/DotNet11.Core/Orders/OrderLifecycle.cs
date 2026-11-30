namespace DotNet11.Core.Orders;

public union CancelOutcome(Cancelled, OrderError);

public union ShipOutcome(Shipped, OrderError);

/// <summary>
/// Decides whether an order may move to <see cref="Cancelled"/> or <see cref="Shipped"/>.
/// The caller stores the result. These methods do not talk to a database.
/// </summary>
public static class OrderLifecycle
{
    public static CancelOutcome Cancel(OrderStatus current, string reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
        {
            return new OrderError("reason", "Reason is required.");
        }

        return current switch
        {
            Cancelled => new OrderError("cancelled", "The order is already cancelled."),
            Shipped => new OrderError("shipped", "A shipped order cannot be cancelled."),
            Draft or Submitted => new Cancelled(reason.Trim()),
        };
    }

    public static ShipOutcome Ship(OrderStatus current, string trackingNumber)
    {
        if (string.IsNullOrWhiteSpace(trackingNumber))
        {
            return new OrderError("tracking", "Tracking number is required.");
        }

        return current switch
        {
            Shipped => new OrderError("shipped", "The order is already shipped."),
            Cancelled => new OrderError("cancelled", "A cancelled order cannot be shipped."),
            Draft or Submitted => new Shipped(trackingNumber.Trim()),
        };
    }
}
