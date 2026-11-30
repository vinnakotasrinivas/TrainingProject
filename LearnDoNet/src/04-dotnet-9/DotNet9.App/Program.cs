using DotNet9.Language;

Print("1. Runtime and language");
Console.WriteLine($"Runtime version: {Environment.Version}");
Console.WriteLine("This project targets net9.0, so the compiler uses C# 13.");

Print("2. params collection");
Console.WriteLine(SkuList.Join("WID-1", "WID-2", "WID-3"));

Print("3. The \\e escape");
Console.WriteLine($@"'\e' is U+{(int)Escapes.Escape:X4}");

Print("4. The Lock type");
Console.WriteLine($"Next order number: {OrderCounter.Next()}");
Console.WriteLine($"Next order number: {OrderCounter.Next()}");

Print("5. Partial property");
OrderLabel label = new() { Sku = "  wid-1  " };
Console.WriteLine($"Stored SKU: {label.Sku}");

Print("6. Index from the end in an initializer");
RecentSkus recent = RecentSkus.WithLast("WID-9");
Console.WriteLine($"Last slot: {recent.Items[^1]}");
Console.WriteLine($"First slot stays empty: '{recent.Items[0]}'");

Print("7. ref struct passed to a generic method");
Console.WriteLine($"Length of WID-1: {SpanPass.LengthOf("WID-1")}");

static void Print(string title)
{
    Console.WriteLine();
    Console.WriteLine(title);
}
