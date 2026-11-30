using DotNet6.Language;

namespace DotNet6.Tests;

public class LanguageFeatureTests
{
    [Fact]
    public void RecordStruct_AddsWithACopy()
    {
        Money total = new Money(10m).Add(new Money(2.5m));

        Assert.Equal(12.5m, total.Amount);
    }

    [Fact]
    public void ConstantInterpolation_BuildsTheCodeAtCompileTime()
    {
        Assert.Equal("ORD-DRAFT", Codes.Draft);
    }

    [Fact]
    public void ExtendedPropertyPattern_ReadsANestedMember()
    {
        Assert.Equal("widget", Tickets.Describe(new Ticket(new OrderLine("WID-1", 2))));
        Assert.Equal("empty", Tickets.Describe(new Ticket(new OrderLine("WID-9", 0))));
    }

    [Fact]
    public void CallerArgumentExpression_NamesTheArgument()
    {
        Assert.Equal("wid-1", Guard.Require("  wid-1  "));

        string sku = " ";
        ArgumentException error = Assert.Throws<ArgumentException>(() => Guard.Require(sku));
        Assert.Contains("sku", error.Message);
    }

    [Fact]
    public void ParameterlessStructConstructor_RunsForNewAndNotForDefault()
    {
        Assert.Equal("NONE", new SkuCode().Value);
        Assert.Null(default(SkuCode).Value);
    }
}
