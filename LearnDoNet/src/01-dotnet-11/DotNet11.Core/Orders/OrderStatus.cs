namespace DotNet11.Core.Orders;

/// <summary>
/// C# 15 closed hierarchy. <c>closed</c> means every direct subclass must live
/// in this assembly, so the compiler knows the full set and can check switches.
/// A closed class is implicitly abstract.
/// </summary>
public closed record class OrderStatus;

public sealed record class Draft : OrderStatus;

public sealed record class Submitted(DateTimeOffset At) : OrderStatus;

public sealed record class Shipped(string TrackingNumber) : OrderStatus;

public sealed record class Cancelled(string Reason) : OrderStatus;

public static class OrderStatusText
{
    public static string Describe(OrderStatus status) => status switch
    {
        Draft => "draft",
        Submitted submitted => $"submitted at {submitted.At:u}",
        Shipped shipped => $"shipped ({shipped.TrackingNumber})",
        Cancelled cancelled => $"cancelled: {cancelled.Reason}",
    };
}
