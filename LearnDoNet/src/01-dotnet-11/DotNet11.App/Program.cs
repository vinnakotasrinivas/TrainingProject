using DotNet11.Core.Orders;
using DotNet11.Core.Platform;

Print("1. Runtime");
Console.WriteLine($"Runtime version: {Environment.Version}");
Console.WriteLine("This project targets net11.0, so the compiler uses C# 15.");

Print("2. Records and nullable references");
Order first = new("ord-1", "WID-1", 2);
Order copy = new("ord-1", "WID-1", 2);
Console.WriteLine($"Value equality: {first == copy}");
Console.WriteLine(first);

Dictionary<string, string> names = new(StringComparer.Ordinal)
{
    ["WID-1"] = "Widget",
    ["WID-2"] = "Gadget",
};
Console.WriteLine($"WID-1 -> {Lookup(names, "WID-1")}");
Console.WriteLine($"WID-9 -> {Lookup(names, "WID-9")}");

Print("3. Collection expressions (C# 15 with-argument)");
HashSet<string> emails = Catalog.NormalizeEmails(
    ["Ada@Example.com", "ada@example.com", "Grace@Example.com"]);
Console.WriteLine($"Unique emails: {emails.Count}");
foreach (string email in emails)
{
    Console.WriteLine($"  {email}");
}

Print("4. Async fan-out");
LoadReport sequential = await Dashboard.LoadSequentialAsync();
LoadReport concurrent = await Dashboard.LoadConcurrentAsync();
PrintReport(sequential);
PrintReport(concurrent);

Print("5. Unions (C# 15) — success or a known error");
(string Sku, int Quantity)[] attempts = [("", 1), ("WID-2", 0), ("WID-1", 2)];
foreach ((string sku, int quantity) in attempts)
{
    OrderResult result = OrderPlacement.Place(sku, quantity);
    Console.WriteLine($"  Place({sku}, {quantity}) -> {OrderPlacement.Describe(result)}");
}

Print("6. Closed hierarchy (C# 15) — a fixed set of states");
OrderStatus[] statuses =
[
    new Draft(),
    new Submitted(DateTimeOffset.Parse("2026-11-26T18:00:00Z")),
    new Shipped("1Z999"),
    new Cancelled("customer"),
];
foreach (OrderStatus status in statuses)
{
    Console.WriteLine($"  {OrderStatusText.Describe(status)}");
}

Print("7. Extension indexer (C# 15)");
IEnumerable<string> skus = ["WID-1", "WID-2", "WID-3"];
Console.WriteLine($"Element at index 1: {skus[1]}");

Print("8. Labeled continue / break (C# 15)");
char[,] warehouse =
{
    { '.', '#', 'G' },
    { '.', '.', 'G' },
};
(int Row, int Column)? goal = WarehouseSearch.FindFirstGoal(warehouse);
Console.WriteLine(goal switch
{
    { } cell => $"  Goal at row {cell.Row}, column {cell.Column}. The '#' on row 0 skipped that aisle.",
    null => "  No goal.",
});

static string Lookup(IReadOnlyDictionary<string, string> catalog, string sku) =>
    catalog.TryGetValue(sku, out string? name) ? name : "(unknown sku)";

static void PrintReport(LoadReport report) =>
    Console.WriteLine($"  {report.Mode,-11} {report.Elapsed.TotalMilliseconds,6:0} ms   {report.Payload}");

static void Print(string title)
{
    Console.WriteLine();
    Console.WriteLine(title);
    Console.WriteLine(new string('-', title.Length));
}
