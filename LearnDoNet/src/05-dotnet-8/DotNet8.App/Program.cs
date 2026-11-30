using DotNet8.Language;

Print("1. Runtime and language");
Console.WriteLine($"Runtime version: {Environment.Version}");
Console.WriteLine("This project targets net8.0, so the compiler uses C# 12.");

Print("2. Primary constructor");
PlacedOrder order = new("  wid-1  ", 2);
Console.WriteLine($"{order.Sku} x {order.Quantity}");

Print("3. Collection expression");
string[] batch = SkuBatch.Append(["WID-1", "WID-2"], "WID-3");
Console.WriteLine(string.Join(", ", batch));

Print("4. Lambda with a default parameter");
Console.WriteLine($"1 is at least 1: {QuantityRules.AtLeast(1)}");
Console.WriteLine($"1 is at least 2: {QuantityRules.AtLeast(1, 2)}");

Print("5. Alias for a tuple");
var counted = CountedSkus.Create("  WID-1  ", 2);
Console.WriteLine($"{counted.Sku} x {counted.Quantity}");

Print("6. ref readonly parameter");
Money left = new(10m);
Money right = new(2.5m);
Console.WriteLine($"Total: {PriceList.Total(in left, in right)}");

Print("7. Inline array");
SkuSlots slots = SkuSlots.Three("WID-1", "WID-2", "WID-3");
Console.WriteLine($"Middle slot: {slots[1]}");

static void Print(string title)
{
    Console.WriteLine();
    Console.WriteLine(title);
}
