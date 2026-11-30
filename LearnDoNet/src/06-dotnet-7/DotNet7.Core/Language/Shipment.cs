namespace DotNet7.Language;

/// <summary>
/// C# 11 <c>required</c>. The compiler rejects <c>new Shipment()</c> until
/// <see cref="TrackingNumber"/> and <see cref="Quantity"/> are set.
/// </summary>
public sealed class Shipment
{
    public required string TrackingNumber { get; init; }

    public required int Quantity { get; init; }
}
