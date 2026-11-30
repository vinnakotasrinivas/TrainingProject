using DotNet7.Language;

Print("1. Runtime and language");
Console.WriteLine($"Runtime version: {Environment.Version}");
Console.WriteLine("This project targets net7.0, so the compiler uses C# 11.");

Print("2. Raw string literal");
Console.WriteLine(SkuNote.Format("WID-1", 2));

Print("3. Required members");
Shipment shipment = new()
{
    TrackingNumber = "1Z999",
    Quantity = 1,
};
Console.WriteLine($"{shipment.TrackingNumber} x {shipment.Quantity}");

Print("4. List patterns");
Console.WriteLine(Route.Describe(Array.Empty<string>()));
Console.WriteLine(Route.Describe(new[] { "WID-1" }));
Console.WriteLine(Route.Describe(new[] { "A", "B", "C" }));

Print("5. File-local type");
Console.WriteLine(SkuText.Show("  wid-1  "));

Print("6. UTF-8 string literal");
Console.WriteLine($"UTF-8 byte count of WID-1: {Labels.Wid1().Length}");

static void Print(string title)
{
    Console.WriteLine();
    Console.WriteLine(title);
}
