using DotNet10.Language;
using DotNet10.Orders;

namespace DotNet10.Tests;

public class LanguageFeatureTests
{
    [Fact]
    public void FieldKeyword_TrimsAndUppercases()
    {
        SkuCode sku = new() { Value = "  wid-1  " };

        Assert.Equal("WID-1", sku.Value);
    }

    [Fact]
    public void ExtensionMembers_ReadAnElementAndACount()
    {
        IEnumerable<string> skus = ["WID-1", "WID-2", "WID-3"];

        Assert.Equal("WID-2", skus.At(1));
        Assert.Equal(3, skus.CountItems);
    }

    [Fact]
    public void NullConditionalAssignment_SkipsANullReceiver()
    {
        Shelf? missing = null;
        Shelf stocked = new();

        Shelf.Relabel(missing, "A1");
        Shelf.Relabel(stocked, "A1");

        Assert.Null(missing);
        Assert.Equal("A1", stocked.Label);
    }

    [Fact]
    public void Nameof_ReadsAnUnboundGeneric()
    {
        Assert.Equal("List", TypeNames.ListName);
    }

    [Fact]
    public void ResultRecord_DescribesAcceptanceAndRejection()
    {
        Assert.Equal(
            "accepted ord-WID-1 for 2 x WID-1",
            OrderPlacement.Describe(OrderPlacement.Place("WID-1", 2)));
        Assert.Equal(
            "sku-required: SKU is required.",
            OrderPlacement.Describe(OrderPlacement.Place("  ", 1)));
    }
}
