# 07 — C# 10 on .NET 6

Folder 07 in the map at the repo root. This is the language tour for the long-term support release before .NET 8. C# 11 is in `src/06-dotnet-7`. C# 12 is in `src/05-dotnet-8`.

The projects target **.NET 6** (`net6.0`). That target selects **C# 10**. The SDK installed here is 11.0.100, which can compile `net6.0` when the .NET 6 targeting pack is present. The process runs on the .NET 6 shared framework. `global.json` still pins SDK 11.0.100.

Every `.cs` file in this folder starts with `namespace DotNet6.Language;` and does not use a pair of braces around the whole file. That file-scoped namespace is a C# 10 feature. The project file also turns on implicit usings, which arrived with the same SDK.

## Run it

From the repo root:

```powershell
dotnet run --project src/07-dotnet-6/DotNet6.App
dotnet test src/07-dotnet-6/DotNet6.Tests
dotnet run src/07-dotnet-6/file-based/Hello.cs
```

The runtime line should start with `6.0`. Leave `--project` off the last command. `Hello.cs` sets `TargetFramework=net6.0` and `PublishAot=false`. SDK 11 compiles a single file with native AOT unless that second line turns it off, and .NET 6 cannot host that form. When the .NET 6 runtime is missing, set `TargetFramework` to a runtime you have, such as `net11.0`, in the three project files and in `Hello.cs`. The root README section "Missing an older runtime" has the steps. The first printed line then shows that newer version.

## Read in this order

1. `DotNet6.App/Program.cs` — the tour, top to bottom.
2. `DotNet6.Core/Language/Money.cs` — a record struct.
3. `DotNet6.Core/Language/Codes.cs` — a constant interpolated string.
4. `DotNet6.Core/Language/Tickets.cs` — an extended property pattern.
5. `DotNet6.Core/Language/Guard.cs` — `CallerArgumentExpression`.
6. `DotNet6.Core/Language/SkuCode.cs` — a parameterless struct constructor.

## What C# 10 adds

**File-scoped namespace.** `namespace DotNet6.Language;` applies to the whole file. You do not wrap every type in braces.

**Record structs.** `readonly record struct Money` is a value type with value equality and `with`. `Add` returns a new struct. It does not change the original.

**Constant interpolated strings.** `$"{Prefix}-DRAFT"` can be a `const` when every piece inside the braces is a constant. The compiler bakes the text into the assembly.

**Extended property patterns.** `{ Line.Sku: "WID-1" }` matches a nested property in one pattern. You do not write `{ Line: { Sku: "WID-1" } }`.

**`CallerArgumentExpression`.** The compiler passes the source text of the argument. `Guard.Require(sku)` can throw `sku is required.` without a second argument for the name.

**Parameterless struct constructors.** `new SkuCode()` runs the constructor and sets `Value` to `"NONE"`. `default(SkuCode)` still means all fields are zero, so `Value` is null. Use `new` when you want the constructor. Use `default` when you want the zero value.

## Where the other features live

C# 11, selected by `net7.0`, adds raw string literals, `required`, list patterns, and `file` types. Those are in `src/06-dotnet-7`.

C# 12, selected by `net8.0`, adds primary constructors, collection expressions, and inline arrays. Those are in `src/05-dotnet-8`.

## Exercises

1. Change `Codes.Draft` so the prefix is `SO`. Confirm the test, then update the expected text.
2. Add an arm to `Tickets.Describe` for quantity greater than 10. A relational pattern such as `{ Line.Quantity: > 10 }` is C# 9, and it compiles here.
3. Call `Guard.Require` with a blank local named `email` and confirm the exception message contains `email`.
