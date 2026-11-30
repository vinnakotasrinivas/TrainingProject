# 03 — C# 14 on .NET 10

Folder 03 in the map at the repo root. C# 15 is in `src/01-dotnet-11`. The Orders API is in `src/02-minimal-api`.

The projects target **.NET 10** (`net10.0`). That target selects **C# 14**. The SDK installed here is 11.0.100, which can compile `net10.0`. The process runs on the .NET 10 shared framework. `global.json` still pins SDK 11.0.100, because a .NET 10 SDK is not installed.

## Run it

From the repo root:

```powershell
dotnet run --project src/03-dotnet-10/DotNet10.App
dotnet test src/03-dotnet-10/DotNet10.Tests
dotnet run src/03-dotnet-10/file-based/Hello.cs
```

The runtime line should start with `10.0`. Leave `--project` off the last command. The first line of `Hello.cs` sets `TargetFramework=net10.0`.

## Read in this order

1. `DotNet10.App/Program.cs` — the tour, top to bottom.
2. `DotNet10.Core/Language/SkuCode.cs` — the `field` keyword.
3. `DotNet10.Core/Language/Sequences.cs` — extension members.
4. `DotNet10.Core/Language/Shelf.cs` — null-conditional assignment.
5. `DotNet10.Core/Language/TypeNames.cs` — `nameof` of an unbound generic.
6. `DotNet10.Core/Orders/OrderPlacement.cs` — a result record, because C# 14 has no `union`.

## What C# 14 adds

**`field`.** Inside a property accessor, `field` is the compiler-generated backing field. `SkuCode` trims and uppercases in the setter and does not declare a `string _value` of its own.

**Extension members.** An `extension` block adds methods and properties to a type you do not own. Callers write `skus.At(1)` and `skus.CountItems`. An extension indexer, `skus[1]`, needs C# 15.

**Null-conditional assignment.** `shelf?.Label = "A1"` assigns only when `shelf` is not null. A null receiver is a no-op, not a throw.

**`nameof` and unbound generics.** `nameof(List<>)` is `"List"`. You do not have to invent a type argument just to read the name.

**No `union` and no `closed`.** Those keywords are C# 15, selected by `net11.0`. On this path a success-or-error value is an abstract record with nested cases, and the switch ends with `_ =>`. The same idea with compiler-checked cases is in `src/01-dotnet-11`.

## Exercises

1. In `SkuCode`, reject a blank value by throwing `ArgumentException` from the setter. Add a test.
2. Add `public bool AnyItems => values.Any();` inside the extension block and print it from `Program.cs`.
3. Add `public sealed record Warning(string Message) : OrderResult;` inside `OrderResult`. Update `Describe`. A type outside `OrderResult` cannot inherit it, because the constructor is private.