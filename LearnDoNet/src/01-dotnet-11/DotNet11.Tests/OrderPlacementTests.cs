using DotNet11.Core.Orders;

namespace DotNet11.Tests;

public class OrderPlacementTests
{
    [Fact]
    public void Place_AcceptsAPositiveQuantity()
    {
        OrderResult result = OrderPlacement.Place("WID-1", 2);

        Assert.Equal("accepted ord-WID-1 for 2 x WID-1", OrderPlacement.Describe(result));
    }

    [Fact]
    public void Place_RejectsABlankSku()
    {
        OrderResult result = OrderPlacement.Place("  ", 1);

        Assert.Equal("sku-required: SKU is required.", OrderPlacement.Describe(result));
    }

    [Fact]
    public void Place_UsesTheCallerPrefix()
    {
        OrderResult result = OrderPlacement.Place("WID-1", 2, "so");

        Assert.Equal("accepted so-WID-1 for 2 x WID-1", OrderPlacement.Describe(result));
    }

    [Fact]
    public void Place_RejectsANonPositiveQuantity()
    {
        OrderResult result = OrderPlacement.Place("WID-2", 0);

        Assert.Equal("quantity: Quantity must be greater than zero.", OrderPlacement.Describe(result));
    }
}
