using DotNet9.Language;

namespace DotNet9.Tests;

public class LanguageFeatureTests
{
    [Fact]
    public void ParamsCollection_JoinsTheArguments()
    {
        Assert.Equal("WID-1, WID-2", SkuList.Join("WID-1", "WID-2"));
    }

    [Fact]
    public void Escape_IsU001B()
    {
        Assert.Equal('\u001b', Escapes.Escape);
    }

    [Fact]
    public void Lock_IssuesIncreasingNumbers()
    {
        int first = OrderCounter.Next();
        int second = OrderCounter.Next();

        Assert.Equal(first + 1, second);
    }

    [Fact]
    public void PartialProperty_TrimsTheAssignedValue()
    {
        OrderLabel label = new() { Sku = "  wid-1  " };

        Assert.Equal("wid-1", label.Sku);
    }

    [Fact]
    public void IndexFromEnd_FillsTheLastSlot()
    {
        RecentSkus recent = RecentSkus.WithLast("WID-9");

        Assert.Equal("WID-9", recent.Items[^1]);
        Assert.Equal("", recent.Items[0]);
    }

    [Fact]
    public void RefStruct_CanBePassedToAGenericMethod()
    {
        Assert.Equal(5, SpanPass.LengthOf("WID-1"));
    }
}
