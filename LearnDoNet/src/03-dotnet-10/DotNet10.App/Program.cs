using DotNet10.Language;
using DotNet10.Orders;

Print("1. Runtime and language");
Console.WriteLine($"Runtime version: {Environment.Version}");
Console.WriteLine("This project targets net10.0, so the compiler uses C# 14.");

Print("2. The field keyword");
SkuCode sku = new() { Value = "  wid-1  " };
Console.WriteLine($"Stored SKU: {sku.Value}");

Print("3. Extension members");
IEnumerable<string> skus = ["WID-1", "WID-2", "WID-3"];
Console.WriteLine($"Element at index 1: {skus.At(1)}");
Console.WriteLine($"Count: {skus.CountItems}");

Print("4. Null-conditional assignment");
Shelf? missing = null;
Shelf stocked = new();
Shelf.Relabel(missing, "A1");
Shelf.Relabel(stocked, "A1");
Console.WriteLine($"Missing shelf label: {missing?.Label ?? "(no shelf)"}");
Console.WriteLine($"Stocked shelf label: {stocked.Label}");

Print("5. nameof of an unbound generic");
Console.WriteLine($"nameof(List<>) is {TypeNames.ListName}");

Print("6. Collection expression");
string[] emails = ["Ada@Example.com", "ada@example.com", "Grace@Example.com"];
HashSet<string> unique = new(emails, StringComparer.OrdinalIgnoreCase);
Console.WriteLine($"Unique emails: {unique.Count}");

Print("7. A result record, the C# 14 stand-in for a union");
(string Sku, int Quantity)[] attempts = [("", 1), ("WID-2", 0), ("WID-1", 2)];
foreach ((string code, int quantity) in attempts)
{
    Console.WriteLine($"  Place({code}, {quantity}) -> {OrderPlacement.Describe(OrderPlacement.Place(code, quantity))}");
}

static void Print(string title)
{
    Console.WriteLine();
    Console.WriteLine(title);
}