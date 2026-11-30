using DotNet8.Language;

namespace DotNet8.Tests;

public class LanguageFeatureTests
{
    [Fact]
    public void PrimaryConstructor_TrimsTheSku()
    {
        PlacedOrder order = new("  wid-1  ", 2);

        Assert.Equal("wid-1", order.Sku);
        Assert.Equal(2, order.Quantity);
    }

    [Fact]
    public void CollectionExpression_AppendsOneSku()
    {
        string[] batch = SkuBatch.Append(["WID-1", "WID-2"], "WID-3");

        Assert.Equal(["WID-1", "WID-2", "WID-3"], batch);
    }

    [Fact]
    public void LambdaDefault_UsesOneWhenMinimumIsOmitted()
    {
        Assert.True(QuantityRules.AtLeast(1));
        Assert.False(QuantityRules.AtLeast(1, 2));
    }

    [Fact]
    public void TupleAlias_NamesTheElements()
    {
        var counted = CountedSkus.Create("  WID-1  ", 2);

        Assert.Equal("WID-1", counted.Sku);
        Assert.Equal(2, counted.Quantity);
    }

    [Fact]
    public void RefReadonly_AddsTheAmounts()
    {
        Assert.Equal(12.5m, PriceList.TotalOf(new Money(10m), new Money(2.5m)));
    }

    [Fact]
    public void InlineArray_StoresThreeSlots()
    {
        SkuSlots slots = SkuSlots.Three("WID-1", "WID-2", "WID-3");

        Assert.Equal("WID-2", slots[1]);
    }
}
