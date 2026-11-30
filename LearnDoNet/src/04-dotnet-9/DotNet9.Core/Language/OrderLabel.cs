namespace DotNet9.Language;

/// <summary>
/// C# 13 partial property. One part declares <see cref="Sku"/>. The other part
/// writes the accessors. The two parts may live in different files.
/// </summary>
public partial class OrderLabel
{
    public partial string Sku { get; set; }
}

public partial class OrderLabel
{
    private string sku = "";

    public partial string Sku
    {
        get => sku;
        set => sku = value.Trim();
    }
}
