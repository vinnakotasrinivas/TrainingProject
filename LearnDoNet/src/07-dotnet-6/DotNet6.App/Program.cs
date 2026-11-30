using DotNet6.Language;

Print("1. Runtime and language");
Console.WriteLine($"Runtime version: {Environment.Version}");
Console.WriteLine("This project targets net6.0, so the compiler uses C# 10.");
Console.WriteLine("Each source file uses a file-scoped namespace: namespace DotNet6.Language;");

Print("2. Record struct");
Money price = new(10m);
Money total = price.Add(new Money(2.5m));
Console.WriteLine($"Total: {total.Amount}");

Print("3. Constant interpolated string");
Console.WriteLine(Codes.Draft);

Print("4. Extended property pattern");
Console.WriteLine(Tickets.Describe(new Ticket(new OrderLine("WID-1", 2))));
Console.WriteLine(Tickets.Describe(new Ticket(new OrderLine("WID-9", 0))));

Print("5. CallerArgumentExpression");
Console.WriteLine(Guard.Require("  wid-1  "));

Print("6. Parameterless struct constructor");
Console.WriteLine($"new SkuCode(): {new SkuCode().Value}");
Console.WriteLine($"default(SkuCode) is null: {default(SkuCode).Value is null}");

static void Print(string title)
{
    Console.WriteLine();
    Console.WriteLine(title);
}
