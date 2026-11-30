using DotNet7.Language;

namespace DotNet7.Tests;

public class LanguageFeatureTests
{
    [Fact]
    public void RawString_KeepsTheLines()
    {
        string note = SkuNote.Format("WID-1", 2);

        Assert.Contains("SKU: WID-1", note);
        Assert.Contains("Quantity: 2", note);
    }

    [Fact]
    public void RequiredMembers_StoreTheValuesYouSet()
    {
        Shipment shipment = new()
        {
            TrackingNumber = "1Z999",
            Quantity = 1,
        };

        Assert.Equal("1Z999", shipment.TrackingNumber);
        Assert.Equal(1, shipment.Quantity);
    }

    [Fact]
    public void ListPattern_DescribesEmptyOneAndMany()
    {
        Assert.Equal("empty", Route.Describe(Array.Empty<string>()));
        Assert.Equal("WID-1", Route.Describe(new[] { "WID-1" }));
        Assert.Equal("A ... C", Route.Describe(new[] { "A", "B", "C" }));
    }

    [Fact]
    public void FileLocalType_NormalizesThroughThePublicMethod()
    {
        Assert.Equal("WID-1", SkuText.Show("  wid-1  "));
    }

    [Fact]
    public void Utf8Literal_IsTheBytesOfTheText()
    {
        Assert.Equal(5, Labels.Wid1().Length);
        Assert.Equal((byte)'W', Labels.Wid1()[0]);
    }
}
